using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
	public class Uyeler
	{
		[Key]
		public int Id { get; set; }
        public string Email { get; set; }
        public string KullaniciAdi { get; set; }
        public string Sifre { get; set; }
    }
}
