using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ReportsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // GET: api/reports/daily?date=2026-12-19
        [HttpGet("daily")]
        public async Task<IActionResult> GetDailyReport([FromQuery] DateTime? date)
        {
            DateTime targetDate = (date ?? DateTime.Today).Date;
            DateTime nextDate = targetDate.AddDays(1);

            var ordersQuery = _context.Orders
                .AsNoTracking()
                .Where(o => o.CreatedDate >= targetDate && o.CreatedDate < nextDate);

            int totalOrders = await ordersQuery.CountAsync();
            decimal totalRevenue = await ordersQuery.SumAsync(o => (decimal?)o.FinalAmount) ?? 0;

            var bestSeller = await _context.OrderDetails
                .AsNoTracking()
                .Where(d => d.Order != null && d.Order.CreatedDate >= targetDate && d.Order.CreatedDate < nextDate)
                .GroupBy(d => d.Product != null ? d.Product.ProductName : "Không xác định")
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalQty = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalQty)
                .Select(x => x.ProductName)
                .FirstOrDefaultAsync();

            return Ok(new
            {
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                BestSeller = bestSeller ?? "Chưa có dữ liệu"
            });
        }
    }
}
