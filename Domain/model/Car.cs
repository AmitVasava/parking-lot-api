using ParkingLotApp.Domain.enums;

namespace ParkingLotApp.Domain.model
{
    public class Car : Vehicle
    {
        public Car(string number) : base(number, VehicleType.CAR)
        {
        }
    }
}
