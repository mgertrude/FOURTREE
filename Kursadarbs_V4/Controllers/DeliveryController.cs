using Kursadarbs_V4.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kursadarbs_V4.Controllers
{
    public class DeliveryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DeliveryController(ApplicationDbContext context)
        {
            _context = context;
        }

  
        public IActionResult Index()
        {
            var deliveryTypes = _context.DeliveryTypes
                .Where(d => d.IsActive)
                .ToList();

            return View(deliveryTypes);
        }

        [HttpPost]
        public IActionResult Select(int deliveryTypeId)
        {
            HttpContext.Session.SetInt32("DeliveryTypeId", deliveryTypeId);

            return RedirectToAction("Index", "Checkout");
        }
    }
}