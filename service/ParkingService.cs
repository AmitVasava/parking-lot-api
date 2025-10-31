using ParkingLotApp.Domain.enums;
using ParkingLotApp.Domain.factory;
using ParkingLotApp.Domain.model;
using ParkingLotApp.DTO;

namespace ParkingLotApp.service
{
    public class ParkingService : IParkingService
    {
        private readonly ParkingLot _lot;
        private readonly EntryGate _entryGate;
        private readonly ExitGate _exitGate;

        public ParkingService(ParkingLot lot, EntryGate entryGate, ExitGate exitGate)
        {
            _lot = lot;
            _entryGate = entryGate;
            _exitGate = exitGate;
            InitializeFloors();
        }

        private void InitializeFloors()
        {
            var floor1 = new ParkingFloor("Floor1");
            floor1.AddSpot(new ParkingSpot("F1S1", VehicleType.BIKE));
            floor1.AddSpot(new ParkingSpot("F1S2", VehicleType.CAR));
            floor1.AddSpot(new ParkingSpot("F1S3", VehicleType.TRUCK));
            floor1.AddSpot(new ParkingSpot("F1S4", VehicleType.CAR));
            _lot.AddFloor(floor1);

            var floor2 = new ParkingFloor("Floor2");
            floor2.AddSpot(new ParkingSpot("F2S1", VehicleType.BIKE));
            floor2.AddSpot(new ParkingSpot("F2S2", VehicleType.CAR));
            _lot.AddFloor(floor2);
        }

        public ParkResponseDto ParkVehicle(ParkRequestDto request)
        {
            var vehicle = VehicleFactory.Create(request.LicensePlate, request.VehicleType);
            var ticket = _entryGate.ParkVehicle(vehicle, request.EntryTime);

            if (ticket == null)
                return null; // controller will translate to 400

            return new ParkResponseDto
            {
                TicketId = ticket.TicketId,
                FloorId = ticket.FloorId,
                SpotId = ticket.SpotId,
                EntryTime = ticket.EntryTime
            };
        }

        public UnparkResponseDto UnparkVehicle(UnparkRequestDto request)
        {
            // Assuming ExitGate.UnparkVehicle will process payment as per your LLD and print/log result.
            _exitGate.UnparkVehicle(request.TicketId, request.ExitTime, request.PaymentMode);

            // You may prefer to return a richer object. For now, return a simple success DTO.
            return new UnparkResponseDto
            {
                TicketId = request.TicketId,
                Status = "Processed"
            };
        }

        public FloorResponseDto AddFloor(FloorRequestDto request)
        {
            var floor = new ParkingFloor(request.FloorId);
            _lot.AddFloor(floor);

            return new FloorResponseDto
            {
                FloorId = request.FloorId,
                Message = $"Floor {request.FloorId} added successfully."
            };
        }

        public SpotResponseDto AddSpot(SpotRequestDto request)
        {
            var floor = _lot.GetFloorById(request.FloorId);
            if (floor == null)
            {
                return new SpotResponseDto
                {
                    FloorId = request.FloorId,
                    SpotId = request.SpotId,
                    Message = "Floor not found."
                };
            }

            Enum.TryParse<VehicleType>(request.VehicleType, true, out var vehicleType);
            floor.AddSpot(new ParkingSpot(request.SpotId, vehicleType));

            return new SpotResponseDto
            {
                FloorId = request.FloorId,
                SpotId = request.SpotId,
                Message = $"Spot {request.SpotId} added to {request.FloorId}."
            };
        }

        public IEnumerable<FloorStatusDto> GetStatus()
        {
            var floors = _lot.GetAllFloors();

            var status = floors.Select(floor => new FloorStatusDto
            {
                FloorId = floor.Id,
                Spots = floor.Spots.Values.Select(spot => new SpotStatusDto
                {
                    SpotId = spot.Id,
                    AllowedType = spot.AllowedType,
                    IsOccupied = spot.IsOccupied()
                }).ToList()
            });

            return status;
        }
    }
}


