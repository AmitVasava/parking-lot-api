using ParkingLotApp.Domain.builder;
using ParkingLotApp.Domain.enums;
using ParkingLotApp.Domain.factory;
using ParkingLotApp.Domain.model;
using ParkingLotApp.Domain.strategy.pricing;
using ParkingLotApp.factory.ParkingLot.Factory;

namespace ParkingLotApp.service
{
    public class ParkingLot
    {
        private static readonly ParkingLot _instance = new ParkingLot();
        public static ParkingLot Instance => _instance;

        private readonly Dictionary<string, ParkingFloor> _floors = new Dictionary<string, ParkingFloor>();
        private readonly Dictionary<string, Ticket> _activeTickets = new Dictionary<string, Ticket>();

        public IPricingStrategy PricingStrategy { get; set; }

        private ParkingLot()
        {
            PricingStrategy = PricingStrategyFactory.Get(PricingStrategyType.TIME_BASED);
        }

        public void AddFloor(ParkingFloor floor)
        {
            _floors[floor.Id] = floor;
        }

        public ParkingFloor? GetFloorById(string floorId)
        {
            _floors.TryGetValue(floorId, out var floor);
            return floor;
        }

        public IEnumerable<ParkingFloor> GetAllFloors()
        {
            return _floors.Values;
        }

        public Ticket ParkVehicle(Vehicle vehicle, DateTime entryTime)
        {
            foreach (var floor in _floors.Values)
            {
                var spot = floor.FindAvailableSpot(vehicle.Type);
                if (spot != null)
                {
                    var ticketId = Guid.NewGuid().ToString();
                    var ticket = new TicketBuilder()
                        .TicketId(ticketId)
                        .EntryTime(entryTime)
                        .Vehicle(vehicle)
                        .FloorId(floor.Id)
                        .SpotId(spot.Id)
                        .Build();

                    _activeTickets[ticketId] = ticket;
                    Console.WriteLine($"Vehicle parked. Ticket: {ticketId}");
                    return ticket;
                }
            }

            Console.WriteLine($"No spot available for vehicle type: {vehicle.Type}");
            return null;
        }

        public void UnparkVehicle(string ticketId, DateTime exitTime, PaymentMode paymentMode)
        {
            if (!_activeTickets.TryGetValue(ticketId, out var ticket))
            {
                Console.WriteLine("Invalid ticket ID.");
                return;
            }

            double fee = PricingStrategy.CalculateFee(ticket.Vehicle.Type, ticket.EntryTime, exitTime);

            var strategy = PaymentStrategyFactory.Get(paymentMode);
            var processor = new PaymentProcessor(strategy);
            bool paid = processor.Pay(ticket, fee);

            if (!paid)
            {
                Console.WriteLine("Vehicle cannot exit. Payment unsuccessful.");
                return;
            }

            var spot = _floors[ticket.FloorId].Spots[ticket.SpotId];
            spot.Vacate();
            _activeTickets.Remove(ticketId);

            Console.WriteLine($"Vehicle exited. Fee charged: {fee}");
        }

        public void PrintStatus()
        {
            foreach (var kvp in _floors)
            {
                var floorId = kvp.Key;
                var floor = kvp.Value;
                Console.WriteLine($"Floor: {floorId}");
                foreach (var spot in floor.Spots.Values)
                {
                    Console.WriteLine($" Spot {spot.Id} [{spot.AllowedType}] - {(spot.IsOccupied() ? "Occupied" : "Free")}");
                }
            }
        }
    }
}
