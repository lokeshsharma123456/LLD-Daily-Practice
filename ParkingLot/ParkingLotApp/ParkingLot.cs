namespace ParkingLotApp
{
    class ParkingLot
    {
        public List<ParkingFloor> parkingFloors;
        // initialize parking lot with given number of floors and spots per floor
        public ParkingLot(int numberOfFloors, int spotsPerFloor)
        {
            parkingFloors = new List<ParkingFloor>();
            for (int i = 0; i < numberOfFloors; i++)
            {
                parkingFloors.Add(new ParkingFloor(spotsPerFloor));
            }
        }
        
        public void parkVehicleAtFloor(int floorIndex, int spotIndex)
        {
            if (floorIndex < 0 || floorIndex >= parkingFloors.Count)
            {
                Console.WriteLine($"Invalid parking floor index. {floorIndex}");
                return;
            }
            if (parkingFloors[floorIndex].parkVehicleAtSpot(spotIndex))
            {
                Console.WriteLine($"Vehicle parked at Floor {floorIndex}, Spot {spotIndex}.");
            }
            else
            {
                Console.WriteLine($"Failed to park at Floor {floorIndex}, Spot {spotIndex}.");
            }
        }
        public void removeVehicle(int floorIndex, int spotIndex)
        {
            if (floorIndex < 0 || floorIndex >= parkingFloors.Count)
            {
                Console.WriteLine($"Invalid parking floor index. {floorIndex}");
                return;
            }
            if (spotIndex < 0 || spotIndex >= parkingFloors[floorIndex].parkingSpots.Count)
            {
                Console.WriteLine($"Invalid parking spot index. {spotIndex}");
                return;
            }
            parkingFloors[floorIndex].parkingSpots[spotIndex].removeVehicle();
            Console.WriteLine($"Vehicle removed from Floor {floorIndex}, Spot {spotIndex}.");
        }

        public void firstFreeSpot()
        {
            for (int i = 0; i < parkingFloors.Count; i++)
            {
                var floor = parkingFloors[i];
                for (int j = 0; j < floor.parkingSpots.Count; j++)
                {
                    if (floor.parkingSpots[j].isAvailable())
                    {
                        Console.WriteLine($"First free spot found at Floor {i}, Spot {j}.");
                        return;
                    }
                }
            }
            Console.WriteLine("No free spots available.");
        }
    }
}