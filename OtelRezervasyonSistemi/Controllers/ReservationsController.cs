using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OtelRezervasyonSistemi.Data;
using OtelRezervasyonSistemi.Models;
using OtelRezervasyonSistemi.ViewModels;


namespace OtelRezervasyonSistemi.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly AppDbContext _context;

        public ReservationsController(AppDbContext context)
        {
            _context = context;
        }

        // READ
        
        public IActionResult Index()
        {
            // Include ve ThenInclude kullanarak verileri zincirleme çekiyoruz
            var reservations = _context.Reservations
                .Include(r => r.Customer)           // Müşteri bilgisini getir
                .Include(r => r.Room)               // Oda bilgisini getir
                .ThenInclude(room => room.Hotel)    // Odaya bağlı OTEL bilgisini getir (Kritik nokta burası)
                .ToList();

            return View(reservations);
        }

        // CREATE - GET
        public IActionResult Create()
        {
            var viewModel = new ReservationVM
            {
                Reservation = new Reservation(),

                // Müşteri Listesi
                CustomerList = _context.Customers.Select(c => new SelectListItem
                {
                    Value = c.CustomerId.ToString(),
                    Text = c.FullName
                }).ToList(),

                // Otel Listesi (YENİ) - Sayfa açılınca otelleri dolduruyoruz
                HotelList = _context.Hotels.Select(h => new SelectListItem
                {
                    Value = h.HotelId.ToString(),
                    Text = h.Name
                }).ToList(),

                // Oda Listesi (BOŞ) - Önce otel seçilecek, sonra burası dolacak
                RoomList = new List<SelectListItem>()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ReservationVM model)
        {
            // İlişkili tablo hatalarını yoksay
            ModelState.Remove("Reservation.Customer");
            ModelState.Remove("Reservation.Room");

            if (ModelState.IsValid)
            {
                _context.Add(model.Reservation);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            // Hata varsa listeleri tekrar doldur (Yoksa sayfa patlar)
            model.CustomerList = _context.Customers.Select(c => new SelectListItem
            {
                Value = c.CustomerId.ToString(),
                Text = c.FullName
            }).ToList();

            model.RoomList = _context.Rooms.Select(r => new SelectListItem
            {
                Value = r.RoomId.ToString(),
                Text = r.RoomNumber
            }).ToList();

            return View(model);
        }
        

        // DELETE - GET
        public IActionResult Delete(int id)
        {
            var reservation = _context.Reservations
                .Where(r => r.ReservationId == id)
                .Select(r => new Reservation
                {
                    ReservationId = r.ReservationId,
                    CheckInDate = r.CheckInDate,
                    CheckOutDate = r.CheckOutDate,
                    Customer = r.Customer,
                    Room = r.Room
                }).FirstOrDefault();

            if (reservation == null)
                return NotFound();

            return View(reservation);
        }

        // DELETE - POST
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var reservation = _context.Reservations.Find(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            // Senkron sorgu: FirstOrDefaultAsync yerine FirstOrDefault
            var reservation = _context.Reservations
                .Include(r => r.Customer)
                .Include(r => r.Room)
                .FirstOrDefault(m => m.ReservationId == id);

            if (reservation == null) return NotFound();

            return View(reservation);
        }
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            // Senkron arama: FindAsync yerine Find
            var reservation = _context.Reservations.Find(id);
            if (reservation == null) return NotFound();

            var viewModel = new ReservationVM
            {
                Reservation = reservation,

                CustomerList = _context.Customers.Select(c => new SelectListItem
                {
                    Value = c.CustomerId.ToString(),
                    Text = c.FullName
                }).ToList(),

                RoomList = _context.Rooms.Select(r => new SelectListItem
                {
                    Value = r.RoomId.ToString(),
                    Text = r.RoomNumber
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ReservationVM model)
        {
            if (id != model.Reservation.ReservationId) return NotFound();

            ModelState.Remove("Reservation.Customer");
            ModelState.Remove("Reservation.Room");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(model.Reservation);
                    // Senkron kayıt: SaveChangesAsync yerine SaveChanges
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Reservations.Any(e => e.ReservationId == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            // Hata durumunda listeleri tekrar doldur
            model.CustomerList = _context.Customers.Select(c => new SelectListItem
            {
                Value = c.CustomerId.ToString(),
                Text = c.FullName
            }).ToList();

            model.RoomList = _context.Rooms.Select(r => new SelectListItem
            {
                Value = r.RoomId.ToString(),
                Text = r.RoomNumber
            }).ToList();

            return View(model);
        }

        // Bu metod JavaScript tarafından çağırılacak
        public JsonResult GetRoomsByHotel(int hotelId)
        {
            var rooms = _context.Rooms
                .Where(r => r.HotelId == hotelId)
                .Select(r => new
                {
                    value = r.RoomId,
                    text = "No: " + r.RoomNumber + " (" + r.Capacity + " Kişilik - " + r.Price + " TL)"
                })
                .ToList();

            return Json(rooms);
        }
    }
}
