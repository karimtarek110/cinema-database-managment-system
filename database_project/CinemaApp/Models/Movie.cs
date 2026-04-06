namespace CinemaApp.Models
{
    public class Movie
    {
        public int MovieID { get; set; }      // PK (underlined in ER diagram)
        public string Name { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public double Rating { get; set; }

        // Navigation — a Movie Belongs to many Screenings
        public List<Screening> Screenings { get; set; } = new List<Screening>();

        public override string ToString() => $"[{MovieID}] {Name} | {Genre} | ⭐ {Rating}";
    }
}
