namespace CinemaApp.Models
{
    public class Screening
    {
        public int ScreeningID { get; set; }   // PK (underlined in ER diagram)
        public DateTime ShowTime { get; set; }

        // FK — Belongs relationship (Movie → Screening, 1:N)
        public int MovieID { get; set; }
        public Movie? Movie { get; set; }

        // FK — Hosts relationship (Room → Screening, N:1)
        public int RoomNumber { get; set; }
        public Room? Room { get; set; }

        // Navigation — a Screening Issues many Tickets
        public List<Ticket> Tickets { get; set; } = new List<Ticket>();

        public override string ToString() =>
            $"[{ScreeningID}] {Movie?.Name ?? "Unknown"} @ {ShowTime:dd/MM/yyyy HH:mm} — Room #{RoomNumber}";
    }
}
