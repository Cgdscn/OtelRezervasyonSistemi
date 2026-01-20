using Microsoft.AspNetCore.Mvc.Rendering;
using OtelRezervasyonSistemi.Models;
using System;
using System.Collections.Generic;

namespace OtelRezervasyonSistemi.ViewModels
{
    public class ReservationVM
    {
        public Reservation Reservation { get; set; }

        // Müşterileri listelemek için
        public IEnumerable<SelectListItem>? CustomerList { get; set; }

        // Otelleri listelemek için (YENİ EKLENDİ)
        // Bu liste sayesinde Create sayfasında ilk dropdown'ı dolduracağız.
        public IEnumerable<SelectListItem>? HotelList { get; set; }

        // Odaları listelemek için
        public IEnumerable<SelectListItem>? RoomList { get; set; }
    }
}

