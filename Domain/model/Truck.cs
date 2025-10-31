using ParkingLotApp.Domain.enums;

namespace ParkingLotApp.Domain.model
{
    public class Truck : Vehicle
    {
        public Truck(string number) : base(number, VehicleType.TRUCK)
        {
        }
    }
}
