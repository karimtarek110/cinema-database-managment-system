namespace CinemaApp.Models
{
    public class Room
    {
        public int RoomNumber { get; set; }   // PK (underlined in ER diagram)
        public int Capacity { get; set; }

        // FK — Room belongs to a Cinema (Contains relationship)
        public int CinemaID { get; set; }
        public Cinema? Cinema { get; set; }

        // Navigation — a Room Hosts many Screenings
        public List<Screening> Screenings { get; set; } = new List<Screening>();

        public override string ToString() => $"Room #{RoomNumber} (Capacity: {Capacity})";
    }
}
