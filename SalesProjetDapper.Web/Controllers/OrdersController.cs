using Microsoft.AspNetCore.Mvc;
using SalesProjetDapper.Web.Dtos.Orders;
using SalesProjetDapper.Web.Services.Orders;

namespace SalesProjetDapper.Web.Controllers
{
	public class OrdersController : Controller
	{
		private readonly IOrderService _orderService;

		public OrdersController(IOrderService orderService)
		{
			_orderService = orderService;
		}

		public IActionResult Index() => View();

		[HttpGet]
		public async Task<IActionResult> Search([FromQuery] OrderFilter orderFilter, CancellationToken ct)
		{
			var result = await _orderService.SearchAsync(orderFilter, ct);
			return Json(result);
		}


		[HttpGet]
		public async Task<IActionResult> Cities(CancellationToken ct)
		{
			var cities = await _orderService.GetCitiesAsync(ct);
			return Json(cities);
		}


		[HttpGet]
		public async Task<IActionResult> Detail(long id, CancellationToken ct)
		{
			var payload = await _orderService.GetByIdAsync(id, ct);
			if (payload is null)
				return NotFound();
			return Json(payload);
		}
		[HttpGet]
		public async Task<IActionResult> Export([FromQuery] OrderFilter orderFilter, CancellationToken ct)
		{
			var bytes = await _orderService.ExportCsvAsync(orderFilter, ct);
			return File(bytes, "text/csv; charset=utf-8", "siparisler.csv");
		}

	}
}
