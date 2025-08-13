using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class krediKarti
    {
        [Key]
        public int Id { get; set; }
        [StringLength(16)]
        public string kartNumarasi { get; set; }
        public string kartKullaniciAdi { get; set; }
        public string sonTarih { get; set; }
        [StringLength(3, MinimumLength = 3)]
        public int cvv { get; set; }
    }
}
