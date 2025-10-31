using ParkingLotApp.Domain.model;

namespace ParkingLotApp.Domain.strategy.payment
{
    public class CardPayment : IPaymentStrategy
    {
        public bool ProcessPayment(Ticket ticket, double amount)
        {
            Console.WriteLine($"Paid {amount} for ticket {ticket.TicketId} via Card.");
            return true;
        }
    }
}