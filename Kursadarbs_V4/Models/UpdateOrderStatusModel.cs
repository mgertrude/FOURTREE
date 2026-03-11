using Microsoft.AspNetCore.Mvc.Rendering;

namespace Kursadarbs_V4.Models
{
    public class UpdateOrderStatusModel
    {
        public int OrderId { get; set; }
        public int OrderStatusId { get; set; }
        public IEnumerable<SelectListItem> OrderStatusList { get; set; }
    }
}
