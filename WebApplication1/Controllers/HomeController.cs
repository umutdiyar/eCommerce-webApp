using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult productDetay()
        {
            return View();
        }

        public IActionResult contact()
        {
            return View();
        }
        public IActionResult login()
        {
            return View();
        }
        public IActionResult main()
        {
            return View();
        }
        public IActionResult orderConfirmation()
        {
            return View();
        }
        private List<Urunler> urunlers = new List<Urunler>
        {
            new Urunler{Id = 20540, productName = "Çok Cepli Gömlek", productPrice = 1050, ImageUrl = "product-2.jpg"},
            new Urunler{Id = 20541, productName = "Ayakkabý", productPrice = 4000, ImageUrl = "product-3.jpg"},
            new Urunler{Id = 20542, productName = "Sweatshirt", productPrice = 2600, ImageUrl = "product-4.jpg"},
            new Urunler{Id = 20543, productName = "Dökümlü Eþarp", productPrice = 450, ImageUrl = "product-6.jpg"},
            new Urunler{Id = 20544, productName = "Sýrt Çantasý", productPrice = 650, ImageUrl = "product-7.jpg"},
            new Urunler{Id = 20545, productName = "Kumaþ Tiþört", productPrice = 500, ImageUrl = "product-8.jpg"},
            new Urunler{Id = 20546, productName = "Basic Tiþört", productPrice = 450, ImageUrl = "product-9.jpg"},
            new Urunler{Id = 20547, productName = "Burberry Touch Edit", productPrice = 1999, ImageUrl = "product-10.jpg"},
            new Urunler{Id = 20548, productName = "Çanta", productPrice = 1050, ImageUrl = "product-11.jpg"},
            new Urunler{Id = 20549, productName = "Sweatshirt", productPrice = 1050, ImageUrl = "product-12.jpg"},
            new Urunler{Id = 20550, productName = "Çanta", productPrice = 600, ImageUrl = "product-13.jpg"},
            new Urunler{Id = 20551, productName = "Prada", productPrice = 13400, ImageUrl = "product-14.jpg"},
        };
        private static List<Urunler> cart = new List<Urunler>();
        public IActionResult shop()
        {
            return View(urunlers);
        }

        // Ürünü sepete ekleme iþlemi.
        [HttpPost]
        public ActionResult addSepet(int id)
        {
            Urunler urunler = urunlers.FirstOrDefault(p => p.Id == id);
            if (urunler != null)
            {
                cart.Add(urunler);
            }

            return RedirectToAction("shopDetails");
        }
        // Ürünü sepetten silme iþlemi.
        public ActionResult RemoveFromCart(int id)
        {
            Urunler urunler = cart.FirstOrDefault(p => p.Id == id);
            if (urunler != null)
            {
                cart.Remove(urunler);
            }
            return RedirectToAction("shopDetails");
        }
        // Sepet'e ekleneni veri tabanýna ekleme.
        [HttpPost]
        public ActionResult ConfirmCart()
        {
            AppDbContext _context = new AppDbContext();
            foreach (var item in cart)
            {
                var cartItem = new ProductItem
                {
                    productNameTable = item.productName,
                    productPriceTable = item.productPrice,
                };
                _context.ProductItems.Add(cartItem);
            }
            _context.SaveChanges();
            return RedirectToAction("orderConfirmation", "Home");
        }

        public IActionResult shopDetails()
        {
            return View(cart);
        }
        public IActionResult succes()
        {
            return View();
        }
        public IActionResult profilEdit()
        {
            AppDbContext appDbContext = new AppDbContext();
            var productList = appDbContext.ProductItems.ToList();
            return View(productList);
        }

        [HttpPost]
        public IActionResult Contact(string ad,string soyad,string mesaj)
        {
            return View();
        }
        // Kullanýcý kayýt
		[HttpPost]
		public IActionResult kayit(string ad,string email,string sifre)
		{
            AppDbContext appDbContext = new AppDbContext();
            Uyeler uye = new Uyeler();
            uye.KullaniciAdi = ad;
            uye.Email = email;
            uye.Sifre = sifre;
            appDbContext.Uyelers.Add(uye);
            appDbContext.SaveChanges();
			return RedirectToAction("login", "home");
		}
        // Kullanýcý giriþ
		[HttpPost]
		public IActionResult giris(string email,string sifre)
		{

            AppDbContext appDbContext=new AppDbContext();
            if (appDbContext.Uyelers.FirstOrDefault(x=>x.Email==email && x.Sifre==sifre) != null)
            {
                return RedirectToAction("Index", "home");
            }
            else
            {
                return RedirectToAction("login", "home");
			}
		}
        // Sipariþ oluþturma
        [HttpPost]
        public IActionResult siparisBilgi(string ad, string soyad, string mail, int telefon, string il, string adres, string adresBasligi, int postaKodu)
        {
            AppDbContext appDbContext=new AppDbContext();
            siparisBilgi siparis = new siparisBilgi();
            siparis.ad = ad;
            siparis.soyad = soyad;
            siparis.mail = mail;
            siparis.telefon = telefon;
            siparis.il = il;
            siparis.adres = adres;
            siparis.adresBasligi = adresBasligi;
            siparis.postaKodu = postaKodu;
            appDbContext.siparisBilgis.Add(siparis);
            appDbContext.SaveChanges();
            return RedirectToAction("main", "home");
        }
        // KrediKartý ekleme
        [HttpPost]
        public IActionResult krediKartiBilgi(string kartNumarasi, string kartKullaniciAdi, string sonTarih, int cvv)
        {
            AppDbContext appDbContext=new AppDbContext();
            krediKarti krediKartis = new krediKarti();
            krediKartis.kartNumarasi = kartNumarasi;
            krediKartis.kartKullaniciAdi = kartKullaniciAdi;
            krediKartis.sonTarih = sonTarih;
            krediKartis.cvv = cvv;
            appDbContext.krediKartis.Add(krediKartis);
            appDbContext.SaveChanges();
            return RedirectToAction("succes", "Home");
        }

    }
}
