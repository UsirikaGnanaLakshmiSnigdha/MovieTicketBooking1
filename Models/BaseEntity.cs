namespace MovieTicketBookingSystem.Models
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        public BaseEntity(int id)
        {
            Id = id;
        }
        public abstract void Display();
    }
}