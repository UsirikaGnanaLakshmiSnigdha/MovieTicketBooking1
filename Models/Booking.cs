namespace MovieTicketBookingSystem.Models
{
    public class Booking : BaseEntity
    {
        public Customer Customer { get; set; }
        public Movie Movie { get; set; }
        public Show Show { get; set; }
        public Theater Theater { get; set; }
        public int TicketCount { get; set; }
        public decimal Amount { get; set; }
        public DateTime BookingDate { get; set; }

        public Booking(int bookingId, Customer customer, Movie movie, Show show, Theater theater, int ticketCount, decimal amount)
            : base(bookingId)
        {
            Customer    = customer;
            Movie       = movie;
            Show        = show;
            Theater     = theater;
            TicketCount = ticketCount;
            Amount      = amount;
            BookingDate = DateTime.Today;
        }

        public override void Display()
        {
            Console.WriteLine($"Booking Id        : {Id}");
            Console.WriteLine($"Customer          : {Customer.CustomerName}");
            Console.WriteLine($"Movie             : {Movie.MovieName}");
            Console.WriteLine($"Theater           : {Theater.TheaterName}");
            Console.WriteLine($"Show              : {Show.ShowTime}");
            Console.WriteLine($"Tickets           : {TicketCount}");
            Console.WriteLine($"Amount            : Rs.{Amount}");
            Console.WriteLine($"Remaining Balance : Rs.{Customer.WalletBalance}");
            Console.WriteLine($"Date              : {BookingDate:yyyy-MM-dd}");
        }

        public string ToFileString()
        {
            return
                $"--------------------------------------------------\n" +
                $"Booking Id        : {Id}\n" +
                $"Customer          : {Customer.CustomerName}\n" +
                $"Movie             : {Movie.MovieName}\n" +
                $"Theater           : {Theater.TheaterName}\n" +
                $"Show              : {Show.ShowTime}\n" +
                $"Tickets           : {TicketCount}\n" +
                $"Amount            : Rs.{Amount}\n" +
                $"Remaining Balance : Rs.{Customer.WalletBalance}\n" +
                $"Date              : {BookingDate:yyyy-MM-dd}\n";
        }
    }
}