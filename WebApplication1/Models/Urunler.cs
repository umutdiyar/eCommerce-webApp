using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using WebApplication1.Models;

namespace WebApplication1.Models
{
	public class Urunler
	{
		[Key]
        public int Id { get; set; }
        public string productName { get; set; }
        public decimal productPrice { get; set; }
        public string ImageUrl { get; set; }
    }
}
