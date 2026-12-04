using Microsoft.AspNetCore.Mvc;
using SalesProjetDapper.Web.Dtos.Common;
using SalesProjetDapper.Web.Services.Analytics;
using SalesProjetDapper.Web.Services.Dashboard;
using SalesProjetDapper.Web.Services.Orders;
using System.Diagnostics;

namespace SalesProjetDapper.Web.Controllers
{
	public class BenchController : Controller
	{
	private readonly IDashboardService _dashboardService;
	private readonly IOrderService _orderService;
	private readonly IAnalyticsService _analyticsService;

		public BenchController(IDashboardService dashboardService, IOrderService orderService, IAnalyticsService analyticsService)
		{
			_dashboardService = dashboardService;
			_orderService = orderService;
			_analyticsService = analyticsService;
		}

		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> Run(CancellationToken ct)
		{
			var range = DateRange.Last12Months();
			var sw = new Stopwatch();
			sw.Start();
			await _dashboardService.GetAsync(range, ct);
			var dashboardMs =sw.ElapsedMilliseconds;

			sw.Restart();
			await _orderService.SearchAsync(new Dtos.Orders.OrderFilter
			{
				FromDate = range.From,
				ToDate = range.To,
				Page = 1,
				PageSize = 25,
			},ct);
			var ordersMs = sw.ElapsedMilliseconds;
			sw.Restart();
			await _analyticsService.GetAsync(range, ct);
			var analyticsMs = sw.ElapsedMilliseconds;
			return Json(new
			{
				dashboardMs,
				ordersMs,
				analyticsMs
			});

		}
	}
}
