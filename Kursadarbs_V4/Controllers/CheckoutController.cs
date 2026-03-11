using Kursadarbs_V4.Data;
using Kursadarbs_V4.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kursadarbs_V4.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CheckoutController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>("CartSession") ?? new();
            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            var deliveryTypeId = HttpContext.Session.GetInt32("DeliveryTypeId");
            if (deliveryTypeId == null)
                return RedirectToAction("Index", "Delivery");

            var delivery = _context.DeliveryTypes
                .FirstOrDefault(d => d.Id == deliveryTypeId.Value);

            if (delivery == null)
                return RedirectToAction("Index", "Delivery");

            var model = new CheckoutViewModel
            {
                CartItems = cart,
                CartTotal = cart.Sum(c => c.Total),
                SelectedDelivery = delivery
            };

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>("CartSession") ?? new();
            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            var deliveryTypeId = HttpContext.Session.GetInt32("DeliveryTypeId");
            if (deliveryTypeId == null)
                return RedirectToAction("Index", "Delivery");

            var delivery = _context.DeliveryTypes.Find(deliveryTypeId.Value);
            if (delivery == null)
                return RedirectToAction("Index", "Delivery");

            var user = await _userManager.GetUserAsync(User);

            var order = new Order
            {
                UserId = user!.Id,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Address = model.Address,
                Phone = model.Phone,
                DeliveryTypeId = delivery.Id,
                OrderDate = DateTime.Now,
                TotalPrice = cart.Sum(c => c.Total) + delivery.Price,
                Status = "Saņemts"
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            foreach (var item in cart)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    PriceAtPurchase = item.Price
                });
            }

            _context.SaveChanges();

            HttpContext.Session.Remove("CartSession");
            HttpContext.Session.Remove("DeliveryTypeId");

            return RedirectToAction(nameof(OrderConfirmation), new { id = order.Id });
        }

        public IActionResult OrderConfirmation(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.DeliveryType)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
                return NotFound();

            return View(order);
        }


        public async Task<IActionResult> OrderHistory()
        {
            var user = await _userManager.GetUserAsync(User);

            var orders = _context.Orders
                .Include(o => o.DeliveryType)
                .Where(o => o.UserId == user!.Id)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }
    }
}
