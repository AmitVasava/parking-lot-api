using ParkingLotApp.Domain.enums;
using ParkingLotApp.service;

namespace ParkingLotApp.Domain.model
{
    public class EntryGate : Gate
    {
        public EntryGate(string id) : base(id) { }

        public override GateType GetGateType()
        {
            return GateType.ENTRY;
        }

        public Ticket ParkVehicle(Vehicle vehicle, DateTime entryTime)
        {
            return ParkingLot.Instance.ParkVehicle(vehicle, entryTime);
        }
    }
}
