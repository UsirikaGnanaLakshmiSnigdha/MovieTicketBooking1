using MovieTicketBookingSystem.Interfaces;

namespace MovieTicketBookingSystem.Services
{
    public class UpiPaymentService : IPaymentService
    {
        public bool ProcessPayment(decimal amount)
        {
            Console.WriteLine($"   UPI Payment Successful : Rs.{amount}");
            return true;
        }
    }
}