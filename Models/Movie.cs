namespace MovieTicketBookingSystem.Models
{
    public class Movie : BaseEntity
    {
        public string MovieName { get; set; }
        public string Language { get; set; }
        public int Duration { get; set; }
        public decimal TicketPrice { get; set; }

        public Movie(int movieId, string movieName, string language, int duration, decimal ticketPrice)
            : base(movieId)   
        {
            MovieName   = movieName;
            Language    = language;
            Duration    = duration;
            TicketPrice = ticketPrice;
        }

        
        public override void Display()
        {
            Console.WriteLine($"{Id}. {MovieName}");
            Console.WriteLine($"   Language : {Language}");
            Console.WriteLine($"   Duration : {Duration} mins");
            Console.WriteLine($"   Price    : Rs.{TicketPrice}");
        }
    }
}