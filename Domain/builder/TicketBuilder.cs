using ParkingLotApp.Domain.enums;
using ParkingLotApp.Domain.model;

namespace ParkingLotApp.Domain.builder
{
    public class TicketBuilder
    {
        private readonly Ticket _ticket = new Ticket();

        public TicketBuilder TicketId(string ticketId)
        {
            _ticket.TicketId = ticketId;
            return this;
        }

        public TicketBuilder EntryTime(DateTime entryTime)
        {
            _ticket.EntryTime = entryTime;
            return this;
        }

        public TicketBuilder Vehicle(Vehicle vehicle)
        {
            _ticket.Vehicle = vehicle;
            return this;
        }

        public TicketBuilder FloorId(string floorId)
        {
            _ticket.FloorId = floorId;
            return this;
        }

        public TicketBuilder SpotId(string spotId)
        {
            _ticket.SpotId = spotId;
            return this;
        }

        public TicketBuilder PaymentStatus(PaymentStatus status)
        {
            _ticket.PaymentStatus = status;
            return this;
        }

        public Ticket Build() => _ticket;
    }
}
