using System.ComponentModel.DataAnnotations;

namespace DepoApp.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; }

        public string Tur { get; set; }

        public int Adet { get; set; }

        public double Agirlik { get; set; }

        public string Renk { get; set; }
    }
}