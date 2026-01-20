namespace OtelRezervasyonSistemi.Models
{
    public class Hotel
    {
        public  int HotelId { get; set; }
        public string Name { get; set; }
        public  string City { get; set; }

        public  string Address { get; set; }
        public  string Description { get; set; }
        public  string? ImagePath { get; set; }

        public  ICollection<Room>? Rooms { get; set; }
    }
}
