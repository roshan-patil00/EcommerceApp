namespace EcommerceApp.ViewModel
{
    public class OrderItemViewModel
    {
        public int OrderId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public byte[]? Image { get; set; }

        public int Quantity { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime OrderDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
