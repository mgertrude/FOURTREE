using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Kursadarbs_V4.Data;
using Kursadarbs_V4.Models;

namespace Kursadarbs_V4.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.DeliveryType)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // GET EDIT
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.DeliveryType)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            ViewData["DeliveryTypes"] = new SelectList(
                _context.DeliveryTypes,
                "Id",
                "Name",
                order.DeliveryTypeId
            );

            return View(order);
        }

        // POST EDIT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Order order)
        {
            if (id != order.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["DeliveryTypes"] = new SelectList(
                    _context.DeliveryTypes,
                    "Id",
                    "Name",
                    order.DeliveryTypeId
                );
                return View(order);
            }

            var dbOrder = await _context.Orders.FindAsync(id);
            if (dbOrder == null) return NotFound();

            // Only admin-editable fields
            dbOrder.Status = order.Status;
            dbOrder.DeliveryTypeId = order.DeliveryTypeId;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
