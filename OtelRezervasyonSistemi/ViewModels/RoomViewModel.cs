using Microsoft.AspNetCore.Mvc.Rendering;
using OtelRezervasyonSistemi.Models; // Room ve Hotel modellerinin olduğu namespace

namespace OtelRezervasyonSistemi.ViewModels
{
    public class RoomViewModel
    {
        // Formdaki asp-for="Room.RoomNumber" gibi alanları tutar
        public Room Room { get; set; }

        // Formdaki asp-items="Model.HotelList" için dropdown verisi
        public IEnumerable<SelectListItem>? HotelList { get; set; }

        // Formdaki asp-for="ImageFile" için dosya verisi
        public IFormFile? ImageFile { get; set; }
    }
}
