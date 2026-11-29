using Dapper;
using SalesProjetDapper.Web.Context;
using SalesProjetDapper.Web.Dtos.Common;
using SalesProjetDapper.Web.Dtos.Orders;
using System.Data;
using System.Text;

namespace SalesProjetDapper.Web.Services.Orders
{
	public class OrderService : IOrderService
	{

		private readonly AppDbContext _appDbContext;

		public OrderService(AppDbContext appDbContext)
		{
			_appDbContext = appDbContext;
		}


		public async Task<PagedResult<OrderListItem>> SearchAsync(OrderFilter filter, CancellationToken ct = default)
		{
			using var connection = _appDbContext.CreateConnection();
			var rows = (await connection.QueryAsync<OrderListItem>(
				new CommandDefinition(
					"dbo.sp_GetOrdersPaged",
					new
					{
						filter.Search,
						filter.FromDate,
						filter.ToDate,
						filter.CityId,
						filter.Status,
						filter.MinAmount,
						filter.MaxAmount,
						filter.SortColumn,
						filter.SortDirection,
						filter.Page,
						filter.PageSize,

					},

					commandType: CommandType.StoredProcedure,
					cancellationToken: ct))).AsList();


			var total = rows.Count == 0 ? 0 : rows[0].TotalCount;

			return new PagedResult<OrderListItem>
			{
				Items = rows,
				TotalCount = total,
				Page =filter.Page,
				PageSize = filter.PageSize
			};


		}

		public async Task<IReadOnlyList<LookupItem>> GetCitiesAsync(CancellationToken ct = default)
		{
			const string sql = """
				SELECT CityId AS Id, Name
				FROM dbo.Cities
				ORDER BY Name;
				""";
			using var connection = _appDbContext.CreateConnection();
			var rows = await connection.QueryAsync<LookupItem>(
				new CommandDefinition(sql, cancellationToken: ct));
			return rows.AsList();

		}

		public async Task<OrderDetailPayload?> GetByIdAsync(long orderId, CancellationToken ct=default)
		{
			using var connection = _appDbContext.CreateConnection();
			using var multi = await connection.QueryMultipleAsync(
				new CommandDefinition(
					"dbo.sp_GetOrderDetail",
					new { orderId = orderId },
					commandType: CommandType.StoredProcedure,
					cancellationToken: ct));

			var header = await multi.ReadSingleOrDefaultAsync<OrderHeader>();
			if(header is null)
				return null;

			var lines = (await multi.ReadAsync<OrderLine>()).AsList();
			return new OrderDetailPayload
			{
				Header = header,
				Lines = lines
			};
		}

		public async Task<byte[]> ExportCsvAsync(OrderFilter filter, CancellationToken ct = default)
		{
			filter.Page = 1;
			filter.PageSize = 10000;
			var result = await SearchAsync(filter, ct);

			var sb = new StringBuilder();
			sb.AppendLine("SiparisNo;Musteri;Sehir;Tarih;Tutar;Odeme;Durum");
			foreach (var o in result.Items)
			{
				sb.Append(CsvHucre(o.OrderNumber)).Append(";");
				sb.Append(CsvHucre(o.CustomerName)).Append(";");
				sb.Append(CsvHucre(o.CityName)).Append(";");
				sb.Append(CsvHucre(o.OrderDate.ToString("yyyy-MM-dd HH:mm"))).Append(";");
				sb.Append(o.TotalAmount.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append(";");
				sb.Append(CsvHucre(o.PaymentMethod)).Append(";");
				sb.Append(CsvHucre(o.Status));
				sb.AppendLine();
			}
			var bom = Encoding.UTF8.GetPreamble();
			var govde = Encoding.UTF8.GetBytes(sb.ToString());
			var dosya = new Byte[bom.Length + govde.Length];
			bom.CopyTo(dosya, 0);
			govde.CopyTo(dosya, bom.Length);
			return dosya;

		}

		private static string CsvHucre(string? deger)
		{
			deger ??= "";
			if(deger.Contains('"') || deger.Contains(';') || deger.Contains('\n'))
				return "\"" +  deger.Replace("\"", "\"\"") + "\"";
			return deger;
		}
	}
}
