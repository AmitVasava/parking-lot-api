using ParkingLotApp.Domain.enums;
using ParkingLotApp.Domain.model;
using ParkingLotApp.Domain.strategy.payment;

namespace ParkingLotApp.service
{
    public class PaymentProcessor
    {
        private readonly IPaymentStrategy _strategy;

        public PaymentProcessor(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }

        public bool Pay(Ticket ticket, double amount)
        {
            bool success = _strategy.ProcessPayment(ticket, amount);

            if (success)
            {
                ticket.PaymentStatus = PaymentStatus.SUCCESS;
            }
            else
            {
                ticket.PaymentStatus = PaymentStatus.FAILED;
                Console.WriteLine($"Payment failed for ticket: {ticket.TicketId}");
            }

            return success;
        }
    }
}
