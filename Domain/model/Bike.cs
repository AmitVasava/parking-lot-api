using ParkingLotApp.Domain.enums;

namespace ParkingLotApp.Domain.model
{
    public class Bike : Vehicle
    {
        public Bike(string number) : base(number, VehicleType.BIKE)
        {
        }
    }
}
