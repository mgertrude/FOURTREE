namespace Kursadarbs_V4.Models
{
    public class CheckoutViewModel
    {
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
        public decimal CartTotal { get; set; }

        // Piegādes informācija
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public int DeliveryTypeId { get; set; }
        public List<DeliveryType> DeliveryOptions { get; set; } = new List<DeliveryType>();

        // Selected delivery shown on checkout page (always non-null to avoid view NRE)
        public DeliveryType SelectedDelivery { get; set; } = new DeliveryType();
    }
}
