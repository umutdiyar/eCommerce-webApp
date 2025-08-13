using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class siparisBilgi
    {
        [Key]
        public int Id { get; set; }
        public string ad { get; set; }
        public string soyad { get; set; }
        public string mail { get; set; }
        public int telefon { get; set; }
        public string il { get; set; }
        public string adres { get; set; }
        public string adresBasligi { get; set; }
        public int postaKodu { get; set; }
    }
}
