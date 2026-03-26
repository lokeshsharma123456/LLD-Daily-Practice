using System;

namespace ParkingLotAppV2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Parking Lot System V2 - Test Suite ===");
            Console.WriteLine();

            // Test 1: Basic Parking Lot Creation
            Console.WriteLine("Test 1: Basic Parking Lot Creation");
            ParkingLotV2 parkingLot = new ParkingLotV2(3,new SpotStrategy(5,3,2));
            Console.WriteLine("Parking lot created with 3 floors and spot distribution of 5 bike, 3 car, and 2 truck spots per floor.");
            Console.WriteLine();

            // Test 2: Parking Vehicles
            Console.WriteLine("Test 2: Parking Vehicles");
            ParkingService parkingService = new ParkingService(parkingLot);
            Vehicle bike1 = new Vehicle("b1", VehicleType.Bike);
            Vehicle car1 = new Vehicle("car1", VehicleType.Car);
            Vehicle truck1 = new Vehicle("truck1", VehicleType.Truck);

            parkingService.ParkVehicle(bike1);
            parkingService.ParkVehicle(car1);
            parkingService.ParkVehicle(truck1);
            Console.WriteLine();

                // Test 3: Finding First Free Spot
            Console.WriteLine("Test 3: Finding First Free Spot");
            SpotPosition freeSpotForBike = parkingLot.firstFreeSpot(VehicleType.Bike);
            SpotPosition freeSpotForCar = parkingLot.firstFreeSpot(VehicleType.Car);
            SpotPosition freeSpotForTruck = parkingLot.firstFreeSpot(VehicleType.Truck);


                Console.WriteLine();
    
                // Test 4: Removing Vehicles
            Console.WriteLine("Test 4: Removing Vehicles");
            parkingService.RemoveVehicle(bike1);
            parkingService.RemoveVehicle(car1);
            parkingService.RemoveVehicle(truck1);
            Console.WriteLine();

             // Test 5: Invalid Parking Spot Index
            Console.WriteLine("Test 5: Invalid Parking Spot Index");
            parkingLot.parkVehicleAtFloor(0, 10, VehicleType.Car); // Invalid spot index
            Console.WriteLine();

        }

    }
}