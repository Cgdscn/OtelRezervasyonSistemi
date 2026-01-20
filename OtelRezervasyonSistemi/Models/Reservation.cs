namespace OtelRezervasyonSistemi.Models
{
    public class Reservation
    {
        public int ReservationId { get; set; }

        public int CustomerId { get; set; }
        public int RoomId { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public  Customer Customer { get; set; }
        public  Room Room { get; set; }
    }
}
