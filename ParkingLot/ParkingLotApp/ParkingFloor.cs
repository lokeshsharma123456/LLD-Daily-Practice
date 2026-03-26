namespace ParkingLotApp
{
    class ParkingFloor
    {
        public List<ParkingSpot> parkingSpots { get; set; }

        public ParkingFloor(int numberOfSpots)
        {
            parkingSpots = new List<ParkingSpot>();
            for (int i = 0; i < numberOfSpots; i++)
            {
                parkingSpots.Add(new ParkingSpot());
            }
        }
        public bool parkVehicleAtSpot(int spotIndex)
        {
            if (spotIndex < 0 || spotIndex >= parkingSpots.Count)
            {
                Console.WriteLine($"Invalid parking spot index. {spotIndex}");
                return false;
            }
            return parkingSpots[spotIndex].parkVehicle();
        }
    }
}