namespace ParkingLotAppV2
{
    public class ParkingService : IParkingService
    {
        ParkingLotV2 parkingLot;

        public ParkingService(ParkingLotV2 parkingLot)
        {
            this.parkingLot = parkingLot;
        }
        public SpotPosition FindVehicleSpot(VehicleType vehicleType)
        {
            return parkingLot.firstFreeSpot(vehicleType);
        }

        public bool ParkVehicle(Vehicle vehicle)
        {
            SpotPosition spotPosition = FindVehicleSpot(vehicle.Type);
            if (spotPosition != null)
            {
                parkingLot.parkVehicleAtFloor(spotPosition.floorIndex, spotPosition.spotIndex, vehicle.Type);
                return true;
            }
            Console.WriteLine($"No available spot found for {vehicle.Type}.");
            return false;
        }

        public void RemoveVehicle(SpotPosition spotPosition)
        {
            if (spotPosition != null)
            {
                parkingLot.removeVehicle(spotPosition.floorIndex, spotPosition.spotIndex);
                Console.WriteLine($"Vehicle removed from Floor {spotPosition.floorIndex}, Spot {spotPosition.spotIndex}.");
            }
        }

        
    }
}