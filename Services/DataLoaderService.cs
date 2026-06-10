using MovieTicketBookingSystem.Models;

namespace MovieTicketBookingSystem.Services
{
    public class DataLoaderService
    {
        // -----------------------------------------------
        // Load Movies → Dictionary<int, Movie>
        // Key   = MovieId
        // Value = Movie object
        // -----------------------------------------------
        public Dictionary<int, Movie> LoadMovies(string filePath)
        {
            Dictionary<int, Movie> movies = new Dictionary<int, Movie>();

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;  // skip empty lines
                if (line.StartsWith("#")) continue;              // skip comment lines

                string[] parts = line.Split('|');

                int     movieId     = int.Parse(parts[0]);
                string  movieName   = parts[1];
                string  language    = parts[2];
                int     duration    = int.Parse(parts[3]);
                decimal ticketPrice = decimal.Parse(parts[4]);

                Movie movie = new Movie(movieId, movieName, language, duration, ticketPrice);
                movies.Add(movieId, movie);
            }

            Console.WriteLine($"   Movies Loaded      : {movies.Count}");
            return movies;
        }

        // -----------------------------------------------
        // Load Theaters → Dictionary<int, Theater>
        // Key   = TheaterId
        // Value = Theater object
        // -----------------------------------------------
        public Dictionary<int, Theater> LoadTheaters(string filePath)
        {
            Dictionary<int, Theater> theaters = new Dictionary<int, Theater>();

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;  // skip empty lines
                if (line.StartsWith("#")) continue;              // skip comment lines

                string[] parts = line.Split('|');

                int    theaterId   = int.Parse(parts[0]);
                string theaterName = parts[1];
                string location    = parts[2];

                Theater theater = new Theater(theaterId, theaterName, location);
                theaters.Add(theaterId, theater);
            }

            Console.WriteLine($"   Theaters Loaded    : {theaters.Count}");
            return theaters;
        }

        // -----------------------------------------------
        // Load Shows → List<Show>
        // Using List because multiple shows can exist for same movie
        // -----------------------------------------------
        public List<Show> LoadShows(string filePath)
        {
            List<Show> shows = new List<Show>();

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;  // skip empty lines
                if (line.StartsWith("#")) continue;              // skip comment lines

                string[] parts = line.Split('|');

                int    showId    = int.Parse(parts[0]);
                int    movieId   = int.Parse(parts[1]);
                int    theaterId = int.Parse(parts[2]);
                string showTime  = parts[3];

                Show show = new Show(showId, movieId, theaterId, showTime);
                shows.Add(show);
            }

            Console.WriteLine($"   Shows Loaded       : {shows.Count}");
            return shows;
        }

        // -----------------------------------------------
        // Load Customers → Dictionary<int, Customer>
        // Key   = CustomerId
        // Value = Customer object
        // -----------------------------------------------
        public Dictionary<int, Customer> LoadCustomers(string filePath)
        {
            Dictionary<int, Customer> customers = new Dictionary<int, Customer>();

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;  // skip empty lines
                if (line.StartsWith("#")) continue;              // skip comment lines

                string[] parts = line.Split('|');

                int     customerId   = int.Parse(parts[0]);
                string  customerName = parts[1];
                decimal balance      = decimal.Parse(parts[2]);

                Customer customer = new Customer(customerId, customerName, balance);
                customers.Add(customerId, customer);
            }

            Console.WriteLine($"   Customers Loaded   : {customers.Count}");
            return customers;
        }
    }
}