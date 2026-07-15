using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceApp.Models
{
    public class Product
    {

        public int Id { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        // Image stored in SQL Server
        public byte[]? Image { get; set; }

        // Used only for uploading
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
