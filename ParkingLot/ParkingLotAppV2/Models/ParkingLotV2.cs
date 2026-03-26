namespace ParkingLotAppV2
{
    public class ParkingLotV2
    {
        public List<ParkingFloorV2> parkingFloors;
        // initialize parking lot with given number of floors and spots per floor
        public SpotStrategy spotStrategy;
        public ParkingLotV2(int numberOfFloors, SpotStrategy spotStrategy)
        {
            parkingFloors = new List<ParkingFloorV2>();
            for (int i = 0; i < numberOfFloors; i++)
            {
                parkingFloors.Add(new ParkingFloorV2(i, spotStrategy));
            }
            this.spotStrategy = spotStrategy;
        }
        
        public void parkVehicleAtFloor(int floorIndex, int spotIndex, VehicleType vehicleType)
        {
           
            if (parkingFloors[floorIndex].ParkVehicleAtSpot(spotIndex, vehicleType))
            {
                Console.WriteLine($"{vehicleType} parked at Floor {floorIndex}, Spot {spotIndex}.");
            }
            else
            {
                Console.WriteLine($"{vehicleType} failed to park at Floor {floorIndex}, Spot {spotIndex}.");
            }
        }
        public void removeVehicle(int floorIndex, int spotIndex)
        {
            parkingFloors[floorIndex].RemoveVehicleFromSpot(spotIndex);
            Console.WriteLine($"Vehicle removed from Floor {floorIndex}, Spot {spotIndex}.");
        }

        
        public SpotPosition firstFreeSpot(VehicleType vehicleType)
        {
            for (int i = 0; i < parkingFloors.Count; i++)
            {
                var floor = parkingFloors[i];
                for (int j = 0; j < (spotStrategy.BikeSpotCount + spotStrategy.CarSpotCount + spotStrategy.TruckSpotCount); j++)
                {
                    if (floor.canParkVehicleAtSpot(j, vehicleType))
                    {
                        Console.WriteLine($"First free spot found at Floor {i}, Spot {j}.");
                        return new SpotPosition(i, j);
                    }
                }
            }
            Console.WriteLine("No free spots available.");
            return null;
        }
    }
}