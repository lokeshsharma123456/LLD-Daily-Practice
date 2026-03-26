namespace ParkingLotApp
{
    class ParkingSpot
    {
        public bool isOccupied
        {
            get;
            set;
        }
        public ParkingSpot()
        {
            isOccupied = false;
        }

        public bool isAvailable()
        {
            return !isOccupied;
        }
        public bool parkVehicle()
        {
            if (isOccupied)
            {
                Console.WriteLine("Parking Spot is already occupied.");
                return false;
            }
            isOccupied = true;
            Console.WriteLine("Parking Spot is now occupied.");
            return true;
        }
        public void removeVehicle()
        {
            if (!isOccupied)
            {
                Console.WriteLine("Parking Spot is already empty.");
                return;
            }
            isOccupied = false;
            Console.WriteLine("Parking Spot is now empty.");
        }
    }
}