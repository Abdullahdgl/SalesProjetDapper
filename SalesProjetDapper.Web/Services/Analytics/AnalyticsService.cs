using Dapper;
using SalesProjetDapper.Web.Context;
using SalesProjetDapper.Web.Dtos.Analytics;
using SalesProjetDapper.Web.Dtos.Common;
using System.Data;

namespace SalesProjetDapper.Web.Services.Analytics
{
	public class AnalyticsService : IAnalyticsService
	{
		private readonly AppDbContext _appDbContext;

		public AnalyticsService(AppDbContext appDbContext)
		{
			_appDbContext = appDbContext;
		}

		//1 GetAsync
		public async Task<AnalyticsPayload> GetAsync(DateRange range, CancellationToken ct = default)
		{
			return new AnalyticsPayload
			{
				RepeatCustomers = await GetRepeatAsync(range, ct),
				TopCustomers = await GetTopCustomersAsync(range,20,ct),
				TopCities = await GetTopCitiesAsync(range,20,ct),
				TopProducts = await GetTopProductsAsync(range,20,ct),
				CategoryMonthly = await GetCategoryMontlyAsync(range,ct)

			};
		}

		//2 GetRepeatAsync
		private async Task<RepeatCustomerStats> GetRepeatAsync(DateRange range, CancellationToken ct)
		{
			var current = await RepeatForAsync(range.From, range.To, ct);
			var span = range.To.Date - range.From.Date;
			var prevTo = range.From.Date.AddDays(-1);
			var prevFrom = prevTo - span;
			var previous = await RepeatForAsync(prevFrom, prevTo, ct);

			return new RepeatCustomerStats
			{
				DistinctCustomers = current.Dictinct,
				RepeatCustomers = current.Repeat,
				RepeatRate = Rate(current.Repeat, current.Dictinct),
				PreviousDistinctCustomers= previous.Dictinct,
				PreviousRepeatCustomers = previous.Repeat,
				PreviousRepeatRate = Rate(previous.Repeat, previous.Dictinct),
			};

		}

		//3 RepeatForAsync
		private async Task<(int Dictinct, int Repeat)> RepeatForAsync(DateTime from, DateTime to, CancellationToken ct)
		{
			const string sql = """
				SELECT
				  COUNT(*) AS DistinctCustomers,
				  ISNULL(SUM(CASE WHEN Cnt >= 2 THEN 1 ELSE 0 END),0) AS RepeatCustomers
				  FROM(
				  SELECT CustomerId, COUNT(*) AS Cnt
				  FROM dbo.Orders
				  WHERE OrderDate >= @From AND OrderDate < DATEADD(DAY,1,@To)
				   AND Status IN ('Completed', 'Shipped')
				   GROUP BY CustomerId
				   ) x;

				""";
			using var connection = _appDbContext.CreateConnection();
			return await connection.QuerySingleAsync<(int Dictinct, int Repeat)> (
				new CommandDefinition(sql, new { From = from, To = to, }, cancellationToken: ct));
		}

		// 4 Rate
		private static decimal Rate(int repeat, int distinct)
		{
			if(distinct ==0) return 0;
			return Math.Round(100m * repeat / (decimal)distinct,1);
		}

		// 5 GetTopCustomersAsync
		private async Task<IReadOnlyList<TopCustomerRow>> GetTopCustomersAsync(DateRange range, int top, CancellationToken ct)
		{
			using var connection = _appDbContext.CreateConnection();
			var rows = await connection.QueryAsync<TopCustomerRow>(
				new CommandDefinition(
					"dbo.sp_GetTopCustomersByRevenue",
					new { FromDate = range.From, ToDate = range.To, TopN = top },
					commandType: CommandType.StoredProcedure,
					cancellationToken: ct));
			return rows.ToList();
		}

		//6 GetTopCitiesAsync
		private async Task<IReadOnlyList<NamedMetric>> GetTopCitiesAsync(DateRange range, int top, CancellationToken ct)
		{
			const string sql = """
				SELECT TOP (@Top)
				 c.Name AS Name,
				 SUM(o.TotalAmount) AS Revenue,
				 COUNT(*) AS Quantity
				FROM dbo.Orders o
				INNER JOIN dbo.Cities c ON c.CityId = o.CityId
				WHERE o.OrderDate >= @From AND o.OrderDate < DATEADD(DAY,1,@To)
				 AND o.Status IN ('Completed', 'Shipped')
				GROUP BY c.Name
				ORDER BY Revenue DESC;
				""";
			using var connection = _appDbContext.CreateConnection();
			var rows = await connection.QueryAsync<NamedMetric>(
				new CommandDefinition(sql, new { range.From, range.To, Top = top }, cancellationToken: ct));
			return rows.AsList();

		}

		//7 GetTopProductsAsync
		private async Task<IReadOnlyList<NamedMetric>> GetTopProductsAsync(DateRange range, int top, CancellationToken ct)
		{
			const string sql = """
				SELECT TOP (@Top)
				 p.Name AS Name,
				 SUM(od.LineTotal) AS Revenue,
				 SUM(od.Quantity) AS Quantity
				FROM  dbo.OrderDetails od
				INNER JOIN dbo.Orders o ON o.OrderId = od.OrderId
				INNER JOIN dbo.Products p ON p.ProductId = od.ProductId
				WHERE o.OrderDate >= @From AND o.OrderDate < DATEADD(DAY,1,@To)
				 AND o.Status IN ('Completed','Shipped')
				GROUP BY p.Name
				ORDER BY Quantity DESC, Revenue DESC;
				""";
			using var connection = _appDbContext.CreateConnection();
			var rows = await connection.QueryAsync<NamedMetric>(
				new CommandDefinition(sql, new { range.From, range.To, Top = top }, cancellationToken: ct));
			return rows.AsList();
				
		}

		//8 GetCategoryMontlyAsync
		private async Task<IReadOnlyList<CategoryMonthlyRow>> GetCategoryMontlyAsync(DateRange range, CancellationToken ct)
		{
			const string sql = """
				SELECT 
				   cat.Name AS CategoryName,
				   YEAR(o.OrderDate) AS [Year],
				   MONTH(o.OrderDate) AS [Month],
				   SUM(od.LineTotal) AS Revenue
				FROM dbo.OrderDetails od
				INNER JOIN dbo.Orders o ON o.OrderId = od.OrderId
				INNER JOIN dbo.Products p ON p.ProductId = od.ProductId
				INNER JOIN dbo.Categories cat ON cat.CategoryId = p.CategoryId
				WHERE o.OrderDate >= @From AND o.OrderDate < DATEADD(DAY,1,@To)
				 AND o.Status IN ('Completed','Shipped')
				GROUP BY cat.Name, YEAR(o.OrderDate), MONTH(o.OrderDate)
				ORDER BY [Year], [Month], cat.Name;
				""";
			using var connection = _appDbContext.CreateConnection();
			var rows = await connection.QueryAsync<CategoryMonthlyRow>(
				new CommandDefinition(sql, new { range.From, range.To }, cancellationToken: ct));
			return rows.ToList();
		}



	}
}
