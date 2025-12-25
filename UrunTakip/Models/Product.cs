using System.ComponentModel.DataAnnotations;

namespace UrunTakip.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        public int Quantity { get; set; }

        public string Status
        {
            get
            {
                if (Quantity > 20) return "OK";
                if (Quantity >= 10) return "LOW";
                return "CRITICAL";
            }
        }
    }
}
