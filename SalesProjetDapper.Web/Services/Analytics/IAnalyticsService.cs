using SalesProjetDapper.Web.Dtos.Analytics;
using SalesProjetDapper.Web.Dtos.Common;

namespace SalesProjetDapper.Web.Services.Analytics
{
	public interface IAnalyticsService
	{
		Task<AnalyticsPayload> GetAsync(DateRange range, CancellationToken ct = default);
	}
}
