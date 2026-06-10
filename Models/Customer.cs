namespace MovieTicketBookingSystem.Models
{
    public class Customer : BaseEntity
    {
        public string CustomerName { get; set; }
        public decimal WalletBalance { get; set; }

        public Customer(int customerId, string customerName, decimal walletBalance)
            : base(customerId)
        {
            CustomerName  = customerName;
            WalletBalance = walletBalance;
        }

        public override void Display()
        {
            Console.WriteLine($"{Id}. {CustomerName}");
            Console.WriteLine($"   Balance : Rs.{WalletBalance}");
        }
    }
}
