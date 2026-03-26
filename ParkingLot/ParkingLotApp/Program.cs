using System;

using System;

namespace ParkingLotApp
{

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Parking Lot Simulation ===");

            // Create Parking Lot: 2 floors, 3 spots each
            ParkingLot lot = new ParkingLot(2, 3);

            Console.WriteLine("\n--- Initial State ---");
            PrintStatus(lot);

            // Park some vehicles
            Console.WriteLine("\n--- Parking Vehicles ---");
            lot.parkVehicleAtFloor(0, 1);
            lot.parkVehicleAtFloor(1, 2);

            Console.WriteLine("\n--- After Parking ---");
            PrintStatus(lot);

            // Try invalid parking
            Console.WriteLine("\n--- Invalid Parking ---");
            lot.parkVehicleAtFloor(5, 1); // invalid floor
            lot.parkVehicleAtFloor(0, 10); // invalid spot

            // Remove vehicle
            Console.WriteLine("\n--- Removing Vehicle ---");
            lot.removeVehicle(0,1);

            Console.WriteLine("\n--- After Removing ---");
            PrintStatus(lot);

            // Try removing again (edge case)
            Console.WriteLine("\n--- Removing Again (Edge Case) ---");
            lot.removeVehicle(40,1);

            Console.WriteLine("\n=== Simulation End ===");
        }

        static void PrintStatus(ParkingLot lot)
        {
            for (int i = 0; i < lot.parkingFloors.Count; i++)
            {
                Console.WriteLine($"Floor {i}:");

                var floor = lot.parkingFloors[i];
                for (int j = 0; j < floor.parkingSpots.Count; j++)
                {
                    var spot = floor.parkingSpots[j];
                    Console.WriteLine($"  Spot {j} -> {(spot.isAvailable() ? "Free" : "Occupied")}");
                }
            }
        }
    }
}