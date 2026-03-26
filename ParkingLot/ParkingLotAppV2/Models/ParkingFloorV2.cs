namespace ParkingLotAppV2
{
    public class ParkingFloorV2
    {
        public int FloorNumber { get; }
        public List<ParkingSpotV2> ParkingSpots { get; }
        public bool invalidSpotStrategy(SpotStrategy spotStrategy)
        {
            if(spotStrategy.BikeSpotCount < 0 || spotStrategy.CarSpotCount < 0 || spotStrategy.TruckSpotCount < 0
                || (spotStrategy.BikeSpotCount + spotStrategy.CarSpotCount + spotStrategy.TruckSpotCount) < 0)
            {
                return true;
            }
            return false;
        }
        public ParkingFloorV2(int floorNumber, SpotStrategy spotStrategy)
        {
            
            FloorNumber = floorNumber;
            ParkingSpots = new List<ParkingSpotV2>();
            for (int i = 0; i < spotStrategy.BikeSpotCount; i++)
            {
                ParkingSpots.Add(new ParkingSpotV2(ParkingSpotType.Bike));
            }
            for (int i = 0; i < spotStrategy.CarSpotCount; i++)
            {
                ParkingSpots.Add(new ParkingSpotV2(ParkingSpotType.Car));
            }
            for (int i = 0; i < spotStrategy.TruckSpotCount; i++)
            {
                ParkingSpots.Add(new ParkingSpotV2(ParkingSpotType.Truck));
            }
        }

        public bool ParkVehicleAtSpot(int spotIndex, VehicleType vehicle)
        {
            if (spotIndex < 0 || spotIndex >= ParkingSpots.Count)
            {
                Console.WriteLine($"Invalid parking spot index. {spotIndex}");
                return false;
            }
            
            return ParkingSpots[spotIndex].parkVehicle(vehicle);
        }


        public bool canParkVehicleAtSpot(int spotIndex, VehicleType vehicle)
        {
            if (spotIndex < 0 || spotIndex >= ParkingSpots.Count)
            {
                Console.WriteLine($"Invalid parking spot index. {spotIndex}");
                return false;
            }
            return ParkingSpots[spotIndex].canParkVehicle(vehicle);
        }
         public void RemoveVehicleFromSpot(int spotIndex)
        {
            if (spotIndex < 0 || spotIndex >= ParkingSpots.Count)
            {
                Console.WriteLine($"Invalid parking spot index. {spotIndex}");
                return;
            }
            ParkingSpots[spotIndex].removeVehicle();
         }
    }
}