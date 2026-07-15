namespace EcommerceApp.ViewModel
{
    public class WishlistItemViewModel
    {
        public int WishlistId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public byte[]? Image { get; set; }
    }
}
