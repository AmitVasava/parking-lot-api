using ParkingLotApp.Domain.enums;
using ParkingLotApp.Domain.model;

namespace ParkingLotApp.Domain.factory
{
    public static class VehicleFactory
    {
        public static Vehicle Create(string number, VehicleType type)
        {
            return type switch
            {
                VehicleType.CAR => new Car(number),
                VehicleType.BIKE => new Bike(number),
                VehicleType.TRUCK => new Truck(number),
                _ => throw new ArgumentException($"Unknown vehicle type: {type}")
            };
        }
    }
}
