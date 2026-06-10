using MovieTicketBookingSystem.Models;
using MovieTicketBookingSystem.Services;
using MovieTicketBookingSystem.Exceptions;

namespace MovieTicketBookingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("    MOVIE TICKET BOOKING SYSTEM");
            Console.WriteLine("========================================");
            Console.WriteLine("\n   Loading Data...\n");

            // -----------------------------------------------
            // File Paths
            // -----------------------------------------------
            string baseDir          = AppDomain.CurrentDomain.BaseDirectory;
            string moviesFile       = Path.Combine(baseDir, "Data", "movies.txt");
            string theatersFile     = Path.Combine(baseDir, "Data", "theaters.txt");
            string showsFile        = Path.Combine(baseDir, "Data", "shows.txt");
            string customersFile    = Path.Combine(baseDir, "Data", "customers.txt");
            string bookingsFile     = Path.Combine(baseDir, "Bookings", "bookings.txt");

            // -----------------------------------------------
            // Load All Data using DataLoaderService
            // -----------------------------------------------
            DataLoaderService loader = new DataLoaderService();

            Dictionary<int, Movie>    movies    = loader.LoadMovies(moviesFile);
            Dictionary<int, Theater>  theaters  = loader.LoadTheaters(theatersFile);
            List<Show>                shows     = loader.LoadShows(showsFile);
            Dictionary<int, Customer> customers = loader.LoadCustomers(customersFile);

            Console.WriteLine("\n   All Data Loaded Successfully!");

            // -----------------------------------------------
            // Create BookingService with all loaded data
            // (Dependency Injection)
            // -----------------------------------------------
            BookingService bookingService = new BookingService(
                movies,
                theaters,
                shows,
                customers,
                bookingsFile
            );

            // -----------------------------------------------
            // Main Menu Loop
            // -----------------------------------------------
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("    MOVIE TICKET BOOKING SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine("   1. View Movies");
                Console.WriteLine("   2. View Customers");
                Console.WriteLine("   3. Book Ticket");
                Console.WriteLine("   4. View Booking History");
                Console.WriteLine("   5. Exit");
                Console.WriteLine("========================================");
                Console.Write("Choose Option : ");

                string input = Console.ReadLine();

                try
                {
                    switch (input)
                    {
                        case "1":
                            bookingService.DisplayMovies();
                            break;

                        case "2":
                            bookingService.DisplayCustomers();
                            break;

                        case "3":
                            bookingService.BookTicket();
                            break;

                        case "4":
                            bookingService.ViewBookingHistory();
                            break;

                        case "5":
                            Console.WriteLine("\n   Application Closed. Goodbye!");
                            running = false;
                            break;

                        default:
                            Console.WriteLine("\n   Invalid option. Please choose between 1 and 5.");
                            break;
                    }
                }
                catch (InvalidCustomerException ex)
                {
                    Console.WriteLine($"\n   ERROR : {ex.Message}");
                }
                catch (InvalidMovieException ex)
                {
                    Console.WriteLine($"\n   ERROR : {ex.Message}");
                }
                catch (InvalidShowException ex)
                {
                    Console.WriteLine($"\n   ERROR : {ex.Message}");
                }
                catch (InvalidTicketCountException ex)
                {
                    Console.WriteLine($"\n   ERROR : {ex.Message}");
                }
                catch (InsufficientBalanceException ex)
                {
                    Console.WriteLine($"\n   ERROR : {ex.Message}");
                }
                catch (BookingException ex)
                {
                    Console.WriteLine($"\n   BOOKING ERROR : {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("\n   ERROR : Please enter a valid number.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n   UNEXPECTED ERROR : {ex.Message}");
                }
            }
        }
    }
}