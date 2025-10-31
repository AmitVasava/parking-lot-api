using ParkingLotApp.Domain.enums;

namespace ParkingLotApp.Domain.model
{
    public abstract class Gate
    {
        public string Id { get; }

        protected Gate(string id)
        {
            Id = id;
        }

        public abstract GateType GetGateType();
    }
}
