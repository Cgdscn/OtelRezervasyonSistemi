using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OtelRezervasyonSistemi.Data;
using OtelRezervasyonSistemi.Models;
using OtelRezervasyonSistemi.ViewModels;


namespace OtelRezervasyonSistemi.Controllers
{
    public class RoomsController : Controller
    {
        private readonly AppDbContext _context;

        public RoomsController(AppDbContext context)
        {
            _context = context;
        }

        // READ
        public IActionResult Index()
        {
            var rooms = _context.Rooms
                .Select(r => new Room
                {
                    RoomId = r.RoomId,
                    RoomNumber = r.RoomNumber,
                    Capacity = r.Capacity,
                    Price = r.Price,
                    ImagePath = r.ImagePath,
                    Hotel = r.Hotel
                }).ToList();

            return View(rooms);
        }

        // CREATE - GET
        public IActionResult Create()
        {
            // 1. Dropdown için otelleri veritabanından çekiyoruz
            var hotels = _context.Hotels.ToList();

            // 2. ViewModel'i hazırlıyoruz
            var viewModel = new RoomViewModel
            {
                Room = new Room(), // Boş bir oda nesnesi başlatıyoruz
                HotelList = hotels.Select(h => new SelectListItem
                {
                    Value = h.HotelId.ToString(),
                    Text = h.Name
                }).ToList()
            };

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RoomViewModel model)
        {
            // Validasyon hatalarını temizle (Bunlar formdan gelmiyor, biz dolduruyoruz)
            ModelState.Remove("Room.ImagePath");
            ModelState.Remove("Room.Hotel");

            // --- RESİM KAYDETME İŞLEMİ ---
            if (model.ImageFile != null)
            {
                var extension = Path.GetExtension(model.ImageFile.FileName);
                var newImageName = Guid.NewGuid() + extension;
                var location = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/", newImageName);

                using (var stream = new FileStream(location, FileMode.Create))
                {
                    model.ImageFile.CopyTo(stream);
                }

                // Veritabanına dosya adını yazıyoruz
                model.Room.ImagePath = newImageName;
            }
            else
            {
                // Resim seçilmezse varsayılan resim
                model.Room.ImagePath = "default.png";
            }

            // --- KAYIT İŞLEMİ ---
            if (ModelState.IsValid)
            {
                _context.Add(model.Room);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            // Hata varsa dropdown'ı tekrar doldur (Yoksa sayfa patlar)
            model.HotelList = _context.Hotels.Select(h => new SelectListItem
            {
                Value = h.HotelId.ToString(),
                Text = h.Name
            }).ToList();

            return View(model);
        }

        // DETAILS
        public IActionResult Details(int id)
        {
            var room = _context.Rooms
                .Where(r => r.RoomId == id)
                .Select(r => new Room
                {
                    RoomId = r.RoomId,
                    RoomNumber = r.RoomNumber,
                    Capacity = r.Capacity,
                    Price = r.Price,
                    ImagePath = r.ImagePath,
                    Hotel = r.Hotel
                }).FirstOrDefault();

            if (room == null)
                return NotFound();

            return View(room);
        }

        // EDIT - GET
        public IActionResult Edit(int id)
        {
            var room = _context.Rooms.Find(id);
            if (room == null)
                return NotFound();

            ViewBag.Hotels = new SelectList(_context.Hotels, "HotelId", "Name", room.HotelId);
            return View(room);
        }

        // EDIT - POST (Resim Yükleme Özellikli)
        [HttpPost]
        [ValidateAntiForgeryToken]
        // Parametreye 'IFormFile imageFile' ekledik
        public IActionResult Edit(Room room, IFormFile imageFile)
        {
            // Validasyon temizliği
            ModelState.Remove("ImagePath");
            ModelState.Remove("Hotel");

            // 1. Yeni Resim Seçildi mi?
            if (imageFile != null)
            {
                var extension = Path.GetExtension(imageFile.FileName);
                var newImageName = Guid.NewGuid() + extension;
                var location = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/", newImageName);

                using (var stream = new FileStream(location, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                // Yeni resmi modele ata
                room.ImagePath = newImageName;
            }
            // NOT: Eğer resim seçilmezse, View tarafından 'hidden' input ile 
            // eski resim adı (room.ImagePath) zaten dolu gelir. Bir şey yapmana gerek yok.

            if (ModelState.IsValid)
            {
                _context.Rooms.Update(room);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Hotels = new SelectList(_context.Hotels, "HotelId", "Name", room.HotelId);
            return View(room);
        }

        // DELETE - GET
        public IActionResult Delete(int id)
        {
            var room = _context.Rooms.Find(id);
            if (room == null)
                return NotFound();

            return View(room);
        }

        // DELETE - POST
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var room = _context.Rooms.Find(id);
            if (room != null)
            {
                _context.Rooms.Remove(room);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
