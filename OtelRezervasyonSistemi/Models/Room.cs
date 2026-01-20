namespace OtelRezervasyonSistemi.Models
{
    public class Room
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; }
        public int Capacity { get; set; }
        public decimal Price { get; set; }

      
        public string? ImagePath { get; set; }

        public int HotelId { get; set; }
        public virtual Hotel? Hotel { get; set; }
    }
}