
using SalesProjetDapper.Web.Dtos.Common;
using SalesProjetDapper.Web.Dtos.Orders;

namespace SalesProjetDapper.Web.Services.Orders
{
	public interface IOrderService
	{

		Task<PagedResult<OrderListItem>> SearchAsync(OrderFilter filter, CancellationToken ct = default);
		Task<IReadOnlyList<LookupItem>> GetCitiesAsync( CancellationToken ct = default);
		Task<OrderDetailPayload?> GetByIdAsync(long orderId, CancellationToken ct = default);

		//Excelin açacağı dosya bytle

		Task<byte[]> ExportCsvAsync(OrderFilter filter, CancellationToken ct = default);

	}
}
