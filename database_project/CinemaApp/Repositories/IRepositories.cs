using CinemaApp.Models;

namespace CinemaApp.Repositories
{
    // ─────────────────────────────────────────────────────────────
    //  These interfaces are the CONTRACT.
    //  Right now: InMemory classes implement them (fake data).
    //  Later:     SqlServer classes implement them (real database).
    //  The WPF UI never changes — only the implementation swaps.
    // ─────────────────────────────────────────────────────────────

    public interface ICinemaRepository
    {
        IEnumerable<Cinema> GetAll();
        Cinema? GetById(int id);
        void Add(Cinema cinema);
        void Delete(int id);
    }

    public interface IRoomRepository
    {
        IEnumerable<Room> GetByCinema(int cinemaId);
        Room? GetByNumber(int roomNumber);
        void Add(Room room);
        void Delete(int roomNumber);
    }

    public interface IMovieRepository
    {
        IEnumerable<Movie> GetAll();
        Movie? GetById(int id);
        void Add(Movie movie);
        void Delete(int id);
    }

    public interface IScreeningRepository
    {
        IEnumerable<Screening> GetAll();
        IEnumerable<Screening> GetByMovie(int movieId);
        IEnumerable<Screening> GetByRoom(int roomNumber);
        Screening? GetById(int id);
        void Add(Screening screening);
        void Delete(int id);
    }

    public interface ITicketRepository
    {
        IEnumerable<Ticket> GetByScreening(int screeningId);
        Ticket? GetById(int id);
        void Add(Ticket ticket);
        void Delete(int id);
    }
}
