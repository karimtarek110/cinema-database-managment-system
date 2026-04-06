using CinemaApp.Repositories;
using CinemaApp.Repositories.InMemory;

namespace CinemaApp.Services
{
    /// <summary>
    /// Central place to resolve repository instances.
    ///
    /// ── HOW TO SWITCH TO SQL SERVER LATER ──────────────────────
    /// 1. Your colleague builds SqlCinemaRepository : ICinemaRepository (etc.)
    /// 2. Come back here and replace each "new InMemoryXxx()" with "new SqlXxx()"
    /// 3. Done — the entire WPF UI keeps working with zero other changes.
    /// ────────────────────────────────────────────────────────────
    /// </summary>
    public static class ServiceLocator
    {
        // ↓↓↓  SWAP THESE FOUR LINES when SQL Server is ready  ↓↓↓
        public static ICinemaRepository   Cinemas   { get; } = new InMemoryCinemaRepository();
        public static IRoomRepository     Rooms     { get; } = new InMemoryRoomRepository();
        public static IMovieRepository    Movies    { get; } = new InMemoryMovieRepository();
        public static IScreeningRepository Screenings{ get; } = new InMemoryScreeningRepository();
        public static ITicketRepository   Tickets   { get; } = new InMemoryTicketRepository();
    }
}
