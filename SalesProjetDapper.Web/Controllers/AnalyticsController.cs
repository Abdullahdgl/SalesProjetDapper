using Microsoft.AspNetCore.Mvc;
using SalesProjetDapper.Web.Dtos.Common;
using SalesProjetDapper.Web.Services.Analytics;

namespace SalesProjetDapper.Web.Controllers
{
	public class AnalyticsController : Controller
	{
		private readonly IAnalyticsService _analyticsService;

		public AnalyticsController(IAnalyticsService analyticsService)
		{
			_analyticsService = analyticsService;
		}

		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> Data(DateTime? from, DateTime? to, CancellationToken ct)
		{
			var range = Resolve(from, to);
			var payload = await _analyticsService.GetAsync(range, ct);
			return Json(payload);
		}

		private static DateRange Resolve(DateTime? from, DateTime? to)
		{
			var fallback = DateRange.Last12Months();
			var start = from ?? fallback.From;
			var end = to ?? fallback.To;
			if (end < start)
				(start, end) = (end, start);
			return new DateRange(start.Date, end.Date);
		}

	}
}
