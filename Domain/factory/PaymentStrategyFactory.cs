using ParkingLotApp.Domain.enums;
using ParkingLotApp.Domain.strategy.payment;

namespace ParkingLotApp.Domain.factory
{
    public static class PaymentStrategyFactory
    {
        public static IPaymentStrategy Get(PaymentMode mode)
        {
            return mode switch
            {
                PaymentMode.CASH => new CashPayment(),
                PaymentMode.UPI => new UpiPayment(),
                PaymentMode.CARD => new CardPayment(),
                _ => throw new ArgumentException($"Unknown payment mode: {mode}")
            };
        }
    }
}
