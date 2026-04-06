using CinemaApp.Models;

namespace CinemaApp.Repositories.InMemory
{
    // ─────────────────────────────────────────────────────────────
    //  IN-MEMORY implementations — no database needed right now.
    //  When SQL Server is ready, your colleague creates:
    //      SqlCinemaRepository : ICinemaRepository  (etc.)
    //  and you swap them in ServiceLocator.cs — ONE line change.
    // ─────────────────────────────────────────────────────────────

    public class InMemoryCinemaRepository : ICinemaRepository
    {
        private readonly List<Cinema> _cinemas = new()
        {
            new Cinema { CinemaID = 1, Name = "Grand Cineplex", City = "Cairo", Street = "Tahrir Square",
                Rooms = new List<Room>() },
            new Cinema { CinemaID = 2, Name = "Stars Cinema",   City = "Giza",  Street = "Pyramids Road",
                Rooms = new List<Room>() }
        };

        public IEnumerable<Cinema> GetAll() => _cinemas;
        public Cinema? GetById(int id) => _cinemas.FirstOrDefault(c => c.CinemaID == id);
        public void Add(Cinema cinema) { cinema.CinemaID = _cinemas.Max(c => c.CinemaID) + 1; _cinemas.Add(cinema); }
        public void Delete(int id) { var c = GetById(id); if (c != null) _cinemas.Remove(c); }
    }

    public class InMemoryRoomRepository : IRoomRepository
    {
        private readonly List<Room> _rooms = new()
        {
            new Room { RoomNumber = 1, Capacity = 120, CinemaID = 1 },
            new Room { RoomNumber = 2, Capacity = 80,  CinemaID = 1 },
            new Room { RoomNumber = 3, Capacity = 200, CinemaID = 2 },
        };

        public IEnumerable<Room> GetByCinema(int cinemaId) => _rooms.Where(r => r.CinemaID == cinemaId);
        public Room? GetByNumber(int roomNumber) => _rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);
        public void Add(Room room) => _rooms.Add(room);
        public void Delete(int roomNumber) { var r = GetByNumber(roomNumber); if (r != null) _rooms.Remove(r); }
    }

    public class InMemoryMovieRepository : IMovieRepository
    {
        private readonly List<Movie> _movies = new()
        {
            new Movie { MovieID = 1, Name = "Inception",    Genre = "Sci-Fi",  Rating = 8.8 },
            new Movie { MovieID = 2, Name = "The Godfather",Genre = "Crime",   Rating = 9.2 },
            new Movie { MovieID = 3, Name = "Interstellar", Genre = "Sci-Fi",  Rating = 8.6 },
        };

        public IEnumerable<Movie> GetAll() => _movies;
        public Movie? GetById(int id) => _movies.FirstOrDefault(m => m.MovieID == id);
        public void Add(Movie movie) { movie.MovieID = _movies.Max(m => m.MovieID) + 1; _movies.Add(movie); }
        public void Delete(int id) { var m = GetById(id); if (m != null) _movies.Remove(m); }
    }

    public class InMemoryScreeningRepository : IScreeningRepository
    {
        private readonly List<Screening> _screenings = new()
        {
            new Screening { ScreeningID = 1, MovieID = 1, RoomNumber = 1, ShowTime = DateTime.Now.AddDays(1) },
            new Screening { ScreeningID = 2, MovieID = 2, RoomNumber = 2, ShowTime = DateTime.Now.AddDays(2) },
            new Screening { ScreeningID = 3, MovieID = 3, RoomNumber = 3, ShowTime = DateTime.Now.AddDays(3) },
        };

        public IEnumerable<Screening> GetAll() => _screenings;
        public IEnumerable<Screening> GetByMovie(int movieId) => _screenings.Where(s => s.MovieID == movieId);
        public IEnumerable<Screening> GetByRoom(int roomNumber) => _screenings.Where(s => s.RoomNumber == roomNumber);
        public Screening? GetById(int id) => _screenings.FirstOrDefault(s => s.ScreeningID == id);
        public void Add(Screening screening) { screening.ScreeningID = _screenings.Max(s => s.ScreeningID) + 1; _screenings.Add(screening); }
        public void Delete(int id) { var s = GetById(id); if (s != null) _screenings.Remove(s); }
    }

    public class InMemoryTicketRepository : ITicketRepository
    {
        private readonly List<Ticket> _tickets = new()
        {
            new Ticket { TicketID = 1, ScreeningID = 1, Price = 75.00m },
            new Ticket { TicketID = 2, ScreeningID = 1, Price = 75.00m },
            new Ticket { TicketID = 3, ScreeningID = 2, Price = 90.00m },
        };

        public IEnumerable<Ticket> GetByScreening(int screeningId) => _tickets.Where(t => t.ScreeningID == screeningId);
        public Ticket? GetById(int id) => _tickets.FirstOrDefault(t => t.TicketID == id);
        public void Add(Ticket ticket) { ticket.TicketID = _tickets.Max(t => t.TicketID) + 1; _tickets.Add(ticket); }
        public void Delete(int id) { var t = GetById(id); if (t != null) _tickets.Remove(t); }
    }
}
