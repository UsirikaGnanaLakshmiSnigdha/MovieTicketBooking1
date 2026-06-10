namespace MovieTicketBookingSystem.Exceptions
{
    public class BookingException : Exception
    {
        public BookingException(string message) : base(message) { }
    }


    public class InvalidCustomerException : BookingException
    {
        public InvalidCustomerException(string message) : base(message) { }
    }


    public class InvalidMovieException : BookingException
    {
        public InvalidMovieException(string message) : base(message) { }
    }


    public class InvalidShowException : BookingException
    {
        public InvalidShowException(string message) : base(message) { }
    }


    public class InvalidTicketCountException : BookingException
    {
        public InvalidTicketCountException(string message) : base(message) { }
    }

    public class InsufficientBalanceException : BookingException
    {
        public InsufficientBalanceException(string message) : base(message) { }
    }
}