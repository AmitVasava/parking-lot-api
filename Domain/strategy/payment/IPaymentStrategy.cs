using ParkingLotApp.Domain.model;

namespace ParkingLotApp.Domain.strategy.payment
{
    public interface IPaymentStrategy
    {
        bool ProcessPayment(Ticket ticket, double amount);
    }
}
