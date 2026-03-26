namespace ParkingLotAppV2
{
    public class ParkingSpotV2
    {
        public bool isOccupied{get;set;}
        public ParkingSpotType spotType { get; set; }
        public ParkingSpotV2(ParkingSpotType spotType)
        {
            isOccupied = false;
            this.spotType = spotType;
        }

      
        public bool parkVehicle(VehicleType vehicleType)
        {
            if (isOccupied)
            {
                Console.WriteLine("Parking Spot is already occupied.");
                return false;
            }
            if(vehicleType == VehicleType.Truck && spotType != ParkingSpotType.Truck)
            {
                Console.WriteLine("Trucks can only park in truck spots.");
                return false;
            }
            if (vehicleType == VehicleType.Car && (spotType != ParkingSpotType.Car && spotType != ParkingSpotType.Truck))
            {
                Console.WriteLine("Cars can park in car or truck spots.");
                return false;
            }
          
            isOccupied = true;
            Console.WriteLine($"Parking Spot is now occupied with {vehicleType} parked.");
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

        public bool canParkVehicle(VehicleType vehicleType)
        {
            if (isOccupied)
            {
                return false;
            }
            if(vehicleType == VehicleType.Truck && spotType != ParkingSpotType.Truck)
            {
                return false;
            }
            if (vehicleType == VehicleType.Car && (spotType != ParkingSpotType.Car && spotType != ParkingSpotType.Truck))
            {
                return false;
            }
            return true;
        }
    }
}