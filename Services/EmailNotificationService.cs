using MovieTicketBookingSystem.Interfaces;

namespace MovieTicketBookingSystem.Services
{
    public class EmailNotificationService : INotificationService
    {
        public void SendNotification(string customerName, decimal amount)
        {
            Console.WriteLine($"Email Sent to {customerName} : Booking Successful for Rs.{amount}");
        }
    }
}