using ParkingLotApp.Domain.enums;
using ParkingLotApp.service;

namespace ParkingLotApp.Domain.model
{
    public class ExitGate : Gate
    {
        public ExitGate(string id) : base(id) { }

        public override GateType GetGateType()
        {
            return GateType.EXIT;
        }

        public void UnparkVehicle(string ticketId, DateTime exitTime, PaymentMode paymentMode)
        {
            ParkingLot.Instance.UnparkVehicle(ticketId, exitTime, paymentMode);
        }
    }
}
