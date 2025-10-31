using ParkingLotApp.Domain.enums;
using ParkingLotApp.Domain.strategy.pricing;

namespace ParkingLotApp.factory
{
    namespace ParkingLot.Factory
    {
        public static class PricingStrategyFactory
        {
            public static IPricingStrategy Get(PricingStrategyType type)
            {
                return type switch
                {
                    PricingStrategyType.TIME_BASED => new TimeBasedPricing(),
                    PricingStrategyType.EVENT_BASED => new EventBasedPricing(),
                    _ => throw new System.ArgumentException($"Unknown pricing strategy type: {type}")
                };
            }
        }
    }
}
