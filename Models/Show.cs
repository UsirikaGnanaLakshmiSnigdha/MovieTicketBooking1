namespace MovieTicketBookingSystem.Models
{
    public class Show : BaseEntity
    {
        public int MovieId { get; set; }
        public int TheaterId { get; set; }
        public string ShowTime { get; set; }

        public int ShowId { get; set; }

        public Show(int showId, int movieId, int theaterId, string showTime)
            : base(showId)
        {
            MovieId   = movieId;
            TheaterId = theaterId;
            ShowTime  = showTime;
            ShowId    = showId;
        }

        public override void Display()
        {
            Console.WriteLine($"{Id}. {ShowTime}");
        }
    }
}