using MovieTicketBookingSystem.Exceptions;
using MovieTicketBookingSystem.Interfaces;
using MovieTicketBookingSystem.Models;
using MovieTicketBookingSystem.Services;

namespace MovieTicketBookingSystem.Services
{
    public class BookingService
    {
        // Collections to hold all loaded data
        private Dictionary<int, Movie> _movies;
        private Dictionary<int, Theater> _theaters;
        private List<Show> _shows;
        private Dictionary<int, Customer> _customers;

        // List to hold all bookings made in this session
        private List<Booking> _bookings;

        // Booking id counter
        private int _nextBookingId = 1;

        // File path for saving bookings
        private readonly string _bookingFilePath;

        // Constructor - Dependency Injection of all data
        public BookingService(
            Dictionary<int, Movie> movies,
            Dictionary<int, Theater> theaters,
            List<Show> shows,
            Dictionary<int, Customer> customers,
            string bookingFilePath)
        {
            _movies = movies;
            _theaters = theaters;
            _shows = shows;
            _customers = customers;
            _bookings = new List<Booking>();
            _bookingFilePath = bookingFilePath;
        }

        // -----------------------------------------------
        // OPTION 1 - Display all movies
        // -----------------------------------------------
        public void DisplayMovies()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("           AVAILABLE MOVIES");
            Console.WriteLine("========================================");

            foreach (Movie movie in _movies.Values)
            {
                movie.Display();   // calls overridden Display() from Movie
                Console.WriteLine();
            }
        }

        // -----------------------------------------------
        // OPTION 2 - Display all customers
        // -----------------------------------------------
        public void DisplayCustomers()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("           CUSTOMERS");
            Console.WriteLine("========================================");

            foreach (Customer customer in _customers.Values)
            {
                customer.Display();   // calls overridden Display() from Customer
                Console.WriteLine();
            }
        }

        // -----------------------------------------------
        // OPTION 3 - Full Booking Flow
        // -----------------------------------------------
        public void BookTicket()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("           BOOK TICKET");
            Console.WriteLine("========================================");

            // ---- STEP 1: Select Customer ----
            DisplayCustomers();
            Console.Write("Enter Customer Id : ");
            int customerId = int.Parse(Console.ReadLine());

            if (!_customers.ContainsKey(customerId))
                throw new InvalidCustomerException($"Customer with Id {customerId} does not exist.");

            Customer selectedCustomer = _customers[customerId];
            Console.WriteLine($"\n   Selected Customer : {selectedCustomer.CustomerName}");

            // ---- STEP 2: Select Movie ----
            DisplayMovies();
            Console.Write("Enter Movie Id : ");
            int movieId = int.Parse(Console.ReadLine());

            if (!_movies.ContainsKey(movieId))
                throw new InvalidMovieException($"Movie with Id {movieId} does not exist.");

            Movie selectedMovie = _movies[movieId];
            Console.WriteLine($"\n   Selected Movie : {selectedMovie.MovieName}");

            // ---- STEP 3: Display Shows for selected Movie ----
            // Using LINQ to filter shows for the selected movie
            List<Show> availableShows = _shows.Where(s => s.MovieId == movieId).ToList();

            if (availableShows.Count == 0)
                throw new InvalidShowException("No shows available for the selected movie.");

            Console.WriteLine("\n--- Available Shows ---");
            foreach (Show show in availableShows)
            {
                Console.WriteLine(show.ToString());
            }

            Console.Write("\nEnter Show Id : ");
            int showId = int.Parse(Console.ReadLine());

            Show selectedShow = availableShows.FirstOrDefault(s => s.ShowId == showId);

            if (selectedShow == null)
                throw new InvalidShowException($"Show with Id {showId} is not valid for the selected movie.");

            Theater selectedTheater = _theaters[selectedShow.TheaterId];
            Console.WriteLine($"\n   Selected Show    : {selectedShow.ShowTime}");
            Console.WriteLine($"   Theater          : {selectedTheater.TheaterName}, {selectedTheater.Location}");

            // ---- STEP 4: Enter Ticket Count ----
            Console.Write("\nEnter Number of Tickets : ");
            int ticketCount = int.Parse(Console.ReadLine());

            if (ticketCount <= 0)
                throw new InvalidTicketCountException("Ticket count must be greater than zero.");

            // ---- STEP 5: Calculate Amount ----
            decimal amount = selectedMovie.TicketPrice * ticketCount;

            Console.WriteLine("\n--- Booking Summary ---");
            Console.WriteLine($"   Movie Price  = Rs.{selectedMovie.TicketPrice}");
            Console.WriteLine($"   Ticket Count = {ticketCount}");
            Console.WriteLine($"   Total Amount = Rs.{amount}");

            // ---- STEP 6: Display Balance ----
            Console.WriteLine($"\n   Customer Balance  = Rs.{selectedCustomer.WalletBalance}");
            Console.WriteLine($"   Required Amount   = Rs.{amount}");

            // ---- STEP 7: Validate Balance ----
            if (selectedCustomer.WalletBalance < amount)
                throw new InsufficientBalanceException(
                    $"Insufficient Balance.\n   Available: Rs.{selectedCustomer.WalletBalance} | Required: Rs.{amount}\n   Booking Failed.");

            // ---- STEP 8: Select Payment Method ----
            Console.WriteLine("\n--- Select Payment Method ---");
            Console.WriteLine("   1. UPI");
            Console.WriteLine("   2. Card");
            Console.Write("Choose Option : ");
            int paymentChoice = int.Parse(Console.ReadLine());

            IPaymentService paymentService;

            if (paymentChoice == 1)
                paymentService = new UpiPaymentService();
            else if (paymentChoice == 2)
                paymentService = new CardPaymentService();
            else
                throw new BookingException("Invalid payment method selected.");

            // ---- STEP 9: Process Payment ----
            bool paymentSuccess = paymentService.ProcessPayment(amount);

            if (!paymentSuccess)
                throw new BookingException("Payment failed. Please try again.");

            // ---- STEP 10: Reduce Balance ----
            Console.WriteLine($"\n   Wallet Balance Before : Rs.{selectedCustomer.WalletBalance}");
            selectedCustomer.WalletBalance -= amount;
            Console.WriteLine($"   Wallet Balance After  : Rs.{selectedCustomer.WalletBalance}");

            // ---- STEP 11: Send Notification ----
            INotificationService notificationService = new EmailNotificationService();
            notificationService.SendNotification(selectedCustomer.CustomerName, amount);

            // ---- STEP 12: Create and Save Booking ----
            Booking booking = new Booking(
                _nextBookingId++,
                selectedCustomer,
                selectedMovie,
                selectedShow,
                selectedTheater,
                ticketCount,
                amount
            );

            _bookings.Add(booking);
            SaveBookingToFile(booking);

            // ---- STEP 13: Success Message ----
            Console.WriteLine("\n========================================");
            Console.WriteLine("   Booking Completed Successfully!");
            Console.WriteLine("========================================");
        }

        // -----------------------------------------------
        // OPTION 4 - View Booking History
        // -----------------------------------------------
        public void ViewBookingHistory()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("         BOOKING HISTORY");
            Console.WriteLine("========================================");

            if (!File.Exists(_bookingFilePath))
            {
                Console.WriteLine("   No bookings found.");
                return;
            }

            string content = File.ReadAllText(_bookingFilePath);

            if (string.IsNullOrWhiteSpace(content))
            {
                Console.WriteLine("   No bookings found.");
                return;
            }

            Console.WriteLine(content);
        }

        // -----------------------------------------------
        // Private: Save a Booking to File
        // -----------------------------------------------
        private void SaveBookingToFile(Booking booking)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_bookingFilePath));
            File.AppendAllText(_bookingFilePath, booking.ToFileString() + "\n");
        }
    }
}