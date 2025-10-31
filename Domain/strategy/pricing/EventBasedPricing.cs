using ParkingLotApp.Domain.enums;

namespace ParkingLotApp.Domain.strategy.pricing
{
    public class EventBasedPricing : IPricingStrategy
    {
        // Event pricing: Higher per-hour rates
        private static readonly Dictionary<VehicleType, double> EventHourlyRates = new Dictionary<VehicleType, double>
        {
            { VehicleType.CAR, 50.0 },
            { VehicleType.BIKE, 30.0 },
            { VehicleType.TRUCK, 70.0 }
        };

        public double CalculateFee(VehicleType type, DateTime entryTime, DateTime exitTime)
        {
            var duration = exitTime - entryTime;
            var hours = Math.Ceiling(duration.TotalMinutes / 60.0); // always round up to next hour

            EventHourlyRates.TryGetValue(type, out double ratePerHour);
            return ratePerHour * hours;
        }
    }
}
