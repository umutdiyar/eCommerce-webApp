using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models
{
	public class AppDbContext:DbContext
	{
        public DbSet<Uyeler> Uyelers{ get; set; }
        public DbSet<siparisBilgi> siparisBilgis{ get; set; }
		public DbSet<krediKarti> krediKartis { get; set; }
		public DbSet<Urunler> Urunlers { get; set; }
		public DbSet<ProductItem> ProductItems { get; set; }	


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("Data Source=MSI\\SQLEXPRESS;Initial Catalog=Eticaret;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
		}

	}
}
