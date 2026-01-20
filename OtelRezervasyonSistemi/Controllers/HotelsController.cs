using Microsoft.AspNetCore.Mvc;
using OtelRezervasyonSistemi.Data;
using OtelRezervasyonSistemi.Models;

namespace OtelRezervasyonSistemi.Controllers
{
    public class HotelsController : Controller
    {
        private readonly AppDbContext _context;

        public HotelsController(AppDbContext context)
        {
            _context = context;
        }

        // READ - Listeleme
        public IActionResult Index()
        {
            var hotels = _context.Hotels.ToList();
            return View(hotels);
        }

        // CREATE - GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE - POST
        [HttpPost]
        public IActionResult Create(Hotel hotel)
        {
            ModelState.Remove("Reservations");
            if (ModelState.IsValid)
            {
                _context.Hotels.Add(hotel);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(hotel);
        }

        // DETAILS
        public IActionResult Details(int id)
        {
            var hotel = _context.Hotels.FirstOrDefault(h => h.HotelId == id);
            if (hotel == null)
                return NotFound();

            return View(hotel);
        }

        // EDIT - GET
        public IActionResult Edit(int id)
        {
            var hotel = _context.Hotels.Find(id);
            if (hotel == null)
                return NotFound();

            return View(hotel);
        }

        // EDIT - POST
        [HttpPost]
        public IActionResult Edit(Hotel hotel, IFormFile imageFile) // Buraya imageFile parametresi EKLENDİ
        {
            // Validasyon hatalarını temizle
            ModelState.Remove("Rooms");
            ModelState.Remove("imageFile");

            // 1. Yeni Resim Yüklendi mi?
            if (imageFile != null)
            {
                var extension = Path.GetExtension(imageFile.FileName);
                var newImageName = Guid.NewGuid() + extension;
                var location = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/", newImageName);

                using (var stream = new FileStream(location, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                // Yeni resim adını modele ata
                hotel.ImagePath = newImageName;
            }
            // NOT: Eğer resim seçilmezse, View'daki 'hidden' input sayesinde 
            // hotel.ImagePath içinde zaten eski resim adı gelir. Ekstra bir şey yapmaya gerek yok.

            // 2. Veritabanı Güncelleme
            if (ModelState.IsValid)
            {
                _context.Hotels.Update(hotel);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(hotel);
        }

        // DELETE - GET
        public IActionResult Delete(int id)
        {
            var hotel = _context.Hotels.Find(id);
            if (hotel == null)
                return NotFound();

            return View(hotel);
        }

        // DELETE - POST
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var hotel = _context.Hotels.Find(id);
            if (hotel != null)
            {
                _context.Hotels.Remove(hotel);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
