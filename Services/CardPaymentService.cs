using MovieTicketBookingSystem.Interfaces;

namespace MovieTicketBookingSystem.Services
{
    public class CardPaymentService : IPaymentService
    {
        public bool ProcessPayment(decimal amount)
        {
            Console.WriteLine($"   Card Payment Successful : Rs.{amount}");
            return true;
        }
    }
}