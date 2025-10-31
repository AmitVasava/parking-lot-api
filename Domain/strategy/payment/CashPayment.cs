using ParkingLotApp.Domain.model;

namespace ParkingLotApp.Domain.strategy.payment
{
    public class CashPayment : IPaymentStrategy
    {
        public bool ProcessPayment(Ticket ticket, double amount)
        {
            Console.WriteLine($"Paid {amount} for ticket {ticket.TicketId} via Cash.");
            return true;
        }
    }
}
