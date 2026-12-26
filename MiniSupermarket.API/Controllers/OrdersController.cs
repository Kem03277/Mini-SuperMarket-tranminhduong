using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // GET: api/orders
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .OrderByDescending(o => o.CreatedDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.CreatedDate,
                    o.CashierUsername,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách lẻ",
                    o.TotalItems,
                    o.FinalAmount,
                    o.RewardPoints
                })
                .ToListAsync();

            return Ok(orders);
        }

        // GET: api/orders/{id}/details
        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetOrderDetails(int id)
        {
            var details = await _context.OrderDetails
                .AsNoTracking()
                .Where(d => d.OrderId == id)
                .Select(d => new
                {
                    d.ProductId,
                    ProductName = d.Product != null ? d.Product.ProductName : "",
                    d.Quantity,
                    d.UnitPrice,
                    d.LineTotal
                })
                .ToListAsync();

            return Ok(details);
        }

        // POST: api/orders/checkout
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] PosCheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng trống!" });

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                Customer? customer = null;
                bool isMemberCustomer = false;

                if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    customer = await _context.Customers
                        .FirstOrDefaultAsync(c => c.PhoneNumber == request.CustomerPhone.Trim());
                    isMemberCustomer = customer != null;
                }

                customer ??= await _context.Customers.OrderBy(c => c.CustomerId).FirstOrDefaultAsync();
                if (customer == null)
                    return BadRequest(new { message = "Chưa có dữ liệu khách hàng mặc định trong hệ thống!" });

                decimal finalAmount = 0;
                int totalItems = 0;
                var details = new List<OrderDetail>();

                foreach (var item in request.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                        return BadRequest(new { message = $"Không tìm thấy sản phẩm ID={item.ProductId}" });

                    if (product.StockQuantity < item.Quantity)
                        return BadRequest(new { message = $"Sản phẩm '{product.ProductName}' không đủ tồn kho!" });

                    product.StockQuantity -= item.Quantity;

                    decimal lineTotal = item.UnitPrice * item.Quantity;
                    finalAmount += lineTotal;
                    totalItems += item.Quantity;

                    details.Add(new OrderDetail
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        LineTotal = lineTotal
                    });
                }

                int earnedPoints = (int)(finalAmount / 10000);
                var order = new Order
                {
                    OrderCode = $"HD{DateTime.Now:yyyyMMddHHmmssfff}",
                    CreatedDate = DateTime.Now,
                    CustomerId = customer.CustomerId,
                    CashierUsername = string.IsNullOrWhiteSpace(request.CashierUsername) ? "cashier" : request.CashierUsername,
                    TotalItems = totalItems,
                    FinalAmount = finalAmount,
                    RewardPoints = isMemberCustomer ? earnedPoints : 0,
                    OrderDetails = details
                };

                if (isMemberCustomer)
                {
                    customer.RewardPoints += earnedPoints;
                }

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    order.OrderId,
                    order.OrderCode,
                    order.FinalAmount,
                    order.RewardPoints
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Lỗi thanh toán: " + ex.Message });
            }
        }
    }

    public class PosCheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public List<PosCheckoutItemDto> Items { get; set; } = new();
    }

    public class PosCheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
