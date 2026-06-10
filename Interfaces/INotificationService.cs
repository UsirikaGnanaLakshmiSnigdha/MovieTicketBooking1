namespace MovieTicketBookingSystem.Interfaces
{
    public interface INotificationService
    {
        void SendNotification(string customerName, decimal amount);
    }
}