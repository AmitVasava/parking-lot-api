using ParkingLotApp.Domain.enums;

namespace ParkingLotApp.Domain.strategy.pricing
{
    public interface IPricingStrategy
    {
        double CalculateFee(VehicleType type, DateTime entryTime, DateTime exitTime);
    }
}
