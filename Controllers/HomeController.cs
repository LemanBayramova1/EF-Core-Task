using EF_Core_Task.DAL.Context;
using EF_Core_Task.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EF_Core_Task.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {

            //Product product1 = new Product
            //{
            //    Title = "The Dalmore 25 Year Old",
            //    Category = "Rare Single Malt Scotch",
            //    Price = 1500,
            //    ImageUrl = "kind-1.jpg"
            //};

            //Product product2 = new Product
            //{
            //    Title = "Grey Goose VX Exclusive",
            //    Category = "Super Premium Vodka",
            //    Price = 180,
            //    ImageUrl = "kind-2.jpg"
            //};

            //Product product3 = new Product
            //{
            //    Title = "Dom Pérignon Vintage 2012",
            //    Category = "Vintage Champagne",
            //    Price = 350,
            //    ImageUrl = "kind-3.jpg"
            //};

            //Product product4 = new Product
            //{
            //    Title = "Sassicaia Bolgheri 2019",
            //    Category = "Iconic Italian Red Wine",
            //    Price = 420,
            //    ImageUrl = "kind-4.jpg"
            //};

            //Product product5 = new Product
            //{
            //    Title = "Hennessy Richard Magnum",
            //    Category = "Exquisite Cognac",
            //    Price = 4500,
            //    ImageUrl = "kind-5.jpg"
            //};

            //Product product6 = new Product
            //{
            //    Title = "Chimay Grande Réserve",
            //    Category = "Trappist Belgian Ale",
            //    Price = 25,
            //    ImageUrl = "kind-6.jpg"
            //};

            //Slider slider1 = new Slider
            //{
            //    Text = "Hər bir sifarişim incəliklə paketlənmiş şəkildə gəlir. Estetikaya və müştəri məmnuniyyətinə verdiyiniz dəyər heyranedicidir.",
            //    ImageUrl = "person_1.jpg",
            //    Name = "Kenan Bayramov",
            //    Position = "Lifestyle Blogger"
            //};

            //Slider slider2 = new Slider
            //{
            //    Text = "Regionun ən geniş və orijinal kolleksiyasına sahibsiniz. Hər bir məhsulun həqiqi premium keyfiyyətdə olması sizi fərqləndirir.",
            //    ImageUrl = "person_2.jpg",
            //    Name = "Kamil Memmedov",
            //    Position = "De Quqsto Jurnalı Editoru"
            //};

            //Slider slider3 = new Slider
            //{
            //    Text = "Craft içkilərin dad balansını və nadir tapılan çeşidləri burada tapmaq mümkündür. Keyfiyyət və qiymət balansı mükəmməllidir.",
            //    ImageUrl = "person_3.jpg",
            //    Name = "Taleh Mustafayev",
            //    Position = "Qastronomiya Tənqidçisi"
            //};

            //Slider slider4 = new Slider
            //{
            //    Text = "Şərab menyumuzu yeniləyərkən mütəxəssis məsləhətləri çox kömək oldu. Seçimlər çox zərif və premiumdur.",
            //    ImageUrl = "person_4.jpg",
            //    Name = "Omer Mirzeyev",
            //    Position = "Restoran Sahibi"
            //};

            //Slider slider5 = new Slider
            //{
            //    Text = "Xüsusi günlər və biznes görüşləri üçün tək seçimimdir. Operativ çatdırılma və yüksək xidmət səviyyəsi hər zaman sabitdir.",
            //    ImageUrl = "person_1.jpg",
            //    Name = "Kenan Murselizade",
            //    Position = "Biznesmen"
            //};

            //Slider slider6 = new Slider
            //{
            //    Text = "Yüzlərlə qonağın olduğu tədbirlərdə logistikanı sizə etibar etmək ən düzgün qərarımdır. Güvən və keyfiyyətin tək ünvanısınız.",
            //    ImageUrl = "person_2.jpg",
            //    Name = "Ibrahim Mustafazade",
            //    Position = "Tədbir Təşkilatçısı"
            //};

            //_context.Products.AddRange(product1, product2, product3, product4, product5);
            //_context.Sliders.AddRange(slider1, slider2, slider3, slider4, slider5, slider6);
            //_context.SaveChanges();



            List<Product> products = _context.Products.ToList();
            List<Slider> sliders = _context.Sliders.ToList();
            HomeVM homeVM = new HomeVM
            {
                Products = products,
                Sliders = sliders
            };
            return View(homeVM);
           
        }
    }
}
