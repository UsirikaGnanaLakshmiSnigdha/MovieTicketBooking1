namespace MovieTicketBookingSystem.Models
{
    public class Theater : BaseEntity
    {
        public string TheaterName { get; set; }
        public string Location { get; set; }

        public Theater(int theaterId, string theaterName, string location)
            : base(theaterId)
        {
            TheaterName = theaterName;
            Location    = location;
        }

        public override void Display()
        {
            Console.WriteLine($"{Id}. {TheaterName} - {Location}");
        }
    }
}