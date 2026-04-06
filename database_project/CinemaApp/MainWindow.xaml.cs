using CinemaApp.Models;
using CinemaApp.Services;
using System.Windows;
using System.Windows.Controls;

namespace CinemaApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        // ── STARTUP ────────────────────────────────────────────────
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshAll();
        }

        private void RefreshAll()
        {
            RefreshCinemas();
            RefreshRooms();
            RefreshMovies();
            RefreshScreenings();
            RefreshTickets();
            PopulateComboBoxes();
        }

        // ── COMBO BOX POPULATION ───────────────────────────────────
        private void PopulateComboBoxes()
        {
            CmbRoomCinema.ItemsSource      = ServiceLocator.Cinemas.GetAll().ToList();
            CmbScreeningMovie.ItemsSource  = ServiceLocator.Movies.GetAll().ToList();
            CmbScreeningRoom.ItemsSource   = ServiceLocator.Rooms.GetByCinema(0)
                                             .Concat(ServiceLocator.Rooms.GetByCinema(1))
                                             .Concat(ServiceLocator.Rooms.GetByCinema(2)).ToList()
                                             .DistinctBy(r => r.RoomNumber).ToList();
            // Simpler: get all rooms regardless of cinema
            var allRooms = new List<Room>();
            foreach (var c in ServiceLocator.Cinemas.GetAll())
                allRooms.AddRange(ServiceLocator.Rooms.GetByCinema(c.CinemaID));
            CmbScreeningRoom.ItemsSource    = allRooms;
            CmbTicketScreening.ItemsSource  = ServiceLocator.Screenings.GetAll().ToList();
        }

        // ── CINEMAS ────────────────────────────────────────────────
        private void RefreshCinemas()
        {
            CinemaGrid.ItemsSource = ServiceLocator.Cinemas.GetAll().ToList();
            CinemaStatus.Text = $"{ServiceLocator.Cinemas.GetAll().Count()} cinema(s) loaded.";
        }

        private void AddCinema_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCinemaName.Text)) { ShowError("Cinema name is required."); return; }

            ServiceLocator.Cinemas.Add(new Cinema
            {
                Name   = TxtCinemaName.Text.Trim(),
                City   = TxtCinemaCity.Text.Trim(),
                Street = TxtCinemaStreet.Text.Trim()
            });

            TxtCinemaName.Clear(); TxtCinemaCity.Clear(); TxtCinemaStreet.Clear();
            RefreshCinemas();
            PopulateComboBoxes();
        }

        private void DeleteCinema_Click(object sender, RoutedEventArgs e)
        {
            if (CinemaGrid.SelectedItem is Cinema selected)
            {
                ServiceLocator.Cinemas.Delete(selected.CinemaID);
                RefreshCinemas();
                PopulateComboBoxes();
            }
            else ShowError("Please select a cinema to delete.");
        }

        private void CinemaGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CinemaGrid.SelectedItem is Cinema c)
            {
                TxtCinemaName.Text   = c.Name;
                TxtCinemaCity.Text   = c.City;
                TxtCinemaStreet.Text = c.Street;
            }
        }

        // ── ROOMS ──────────────────────────────────────────────────
        private void RefreshRooms()
        {
            var allRooms = new List<Room>();
            foreach (var c in ServiceLocator.Cinemas.GetAll())
                allRooms.AddRange(ServiceLocator.Rooms.GetByCinema(c.CinemaID));
            RoomGrid.ItemsSource = allRooms;
            RoomStatus.Text = $"{allRooms.Count} room(s) loaded.";
        }

        private void AddRoom_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TxtRoomNumber.Text, out int rn))   { ShowError("Room number must be a number."); return; }
            if (!int.TryParse(TxtRoomCapacity.Text, out int cap)) { ShowError("Capacity must be a number."); return; }
            if (CmbRoomCinema.SelectedValue == null)              { ShowError("Please select a cinema."); return; }

            ServiceLocator.Rooms.Add(new Room
            {
                RoomNumber = rn,
                Capacity   = cap,
                CinemaID   = (int)CmbRoomCinema.SelectedValue
            });

            TxtRoomNumber.Clear(); TxtRoomCapacity.Clear();
            RefreshRooms();
            PopulateComboBoxes();
        }

        private void DeleteRoom_Click(object sender, RoutedEventArgs e)
        {
            if (RoomGrid.SelectedItem is Room r) { ServiceLocator.Rooms.Delete(r.RoomNumber); RefreshRooms(); PopulateComboBoxes(); }
            else ShowError("Please select a room to delete.");
        }

        // ── MOVIES ─────────────────────────────────────────────────
        private void RefreshMovies()
        {
            MovieGrid.ItemsSource = ServiceLocator.Movies.GetAll().ToList();
            MovieStatus.Text = $"{ServiceLocator.Movies.GetAll().Count()} movie(s) loaded.";
        }

        private void AddMovie_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtMovieName.Text))          { ShowError("Movie title is required."); return; }
            if (!double.TryParse(TxtMovieRating.Text, out double rating)) { ShowError("Rating must be a number (0–10)."); return; }

            ServiceLocator.Movies.Add(new Movie
            {
                Name   = TxtMovieName.Text.Trim(),
                Genre  = TxtMovieGenre.Text.Trim(),
                Rating = Math.Clamp(rating, 0, 10)
            });

            TxtMovieName.Clear(); TxtMovieGenre.Clear(); TxtMovieRating.Clear();
            RefreshMovies();
            PopulateComboBoxes();
        }

        private void DeleteMovie_Click(object sender, RoutedEventArgs e)
        {
            if (MovieGrid.SelectedItem is Movie m) { ServiceLocator.Movies.Delete(m.MovieID); RefreshMovies(); PopulateComboBoxes(); }
            else ShowError("Please select a movie to delete.");
        }

        // ── SCREENINGS ─────────────────────────────────────────────
        private void RefreshScreenings()
        {
            ScreeningGrid.ItemsSource = ServiceLocator.Screenings.GetAll().ToList();
            ScreeningStatus.Text = $"{ServiceLocator.Screenings.GetAll().Count()} screening(s) loaded.";
        }

        private void AddScreening_Click(object sender, RoutedEventArgs e)
        {
            if (CmbScreeningMovie.SelectedValue == null) { ShowError("Please select a movie."); return; }
            if (CmbScreeningRoom.SelectedValue == null)  { ShowError("Please select a room."); return; }
            if (DtpShowTime.SelectedDate == null)        { ShowError("Please pick a show date."); return; }

            ServiceLocator.Screenings.Add(new Screening
            {
                MovieID    = (int)CmbScreeningMovie.SelectedValue,
                RoomNumber = (int)CmbScreeningRoom.SelectedValue,
                ShowTime   = DtpShowTime.SelectedDate.Value
            });

            RefreshScreenings();
            PopulateComboBoxes();
        }

        private void DeleteScreening_Click(object sender, RoutedEventArgs e)
        {
            if (ScreeningGrid.SelectedItem is Screening s) { ServiceLocator.Screenings.Delete(s.ScreeningID); RefreshScreenings(); PopulateComboBoxes(); }
            else ShowError("Please select a screening to delete.");
        }

        // ── TICKETS ────────────────────────────────────────────────
        private void RefreshTickets()
        {
            TicketGrid.ItemsSource = ServiceLocator.Tickets.GetByScreening(0)
                .Concat(ServiceLocator.Screenings.GetAll()
                    .SelectMany(s => ServiceLocator.Tickets.GetByScreening(s.ScreeningID)))
                .DistinctBy(t => t.TicketID).ToList();

            // Simpler: collect all tickets across all screenings
            var allTickets = new List<Ticket>();
            foreach (var s in ServiceLocator.Screenings.GetAll())
                allTickets.AddRange(ServiceLocator.Tickets.GetByScreening(s.ScreeningID));
            TicketGrid.ItemsSource = allTickets.DistinctBy(t => t.TicketID).ToList();
            TicketStatus.Text = $"{allTickets.DistinctBy(t => t.TicketID).Count()} ticket(s) loaded.";
        }

        private void AddTicket_Click(object sender, RoutedEventArgs e)
        {
            if (CmbTicketScreening.SelectedValue == null)             { ShowError("Please select a screening."); return; }
            if (!decimal.TryParse(TxtTicketPrice.Text, out decimal p)) { ShowError("Price must be a number."); return; }

            ServiceLocator.Tickets.Add(new Ticket
            {
                ScreeningID = (int)CmbTicketScreening.SelectedValue,
                Price       = p
            });

            TxtTicketPrice.Clear();
            RefreshTickets();
        }

        private void DeleteTicket_Click(object sender, RoutedEventArgs e)
        {
            if (TicketGrid.SelectedItem is Ticket t) { ServiceLocator.Tickets.Delete(t.TicketID); RefreshTickets(); }
            else ShowError("Please select a ticket to delete.");
        }

        // ── HELPERS ────────────────────────────────────────────────
        private static void ShowError(string msg) =>
            MessageBox.Show(msg, "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
