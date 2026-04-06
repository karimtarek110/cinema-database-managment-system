namespace CinemaApp.Models
{
    public class Cinema
    {
        public int CinemaID { get; set; }
        public string Name { get; set; } = string.Empty;

        // Composite: Location = City + Street
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;

        // Navigation property — a Cinema Contains many Rooms
        public List<Room> Rooms { get; set; } = new List<Room>();

        public override string ToString() => $"[{CinemaID}] {Name} — {Street}, {City}";
    }
}
