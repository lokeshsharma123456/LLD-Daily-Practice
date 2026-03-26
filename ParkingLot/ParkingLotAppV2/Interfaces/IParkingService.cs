namespace ParkingLotAppV2
{
    public interface IParkingService
    {
        public SpotPosition FindVehicleSpot(VehicleType vehicle);
        public bool ParkVehicle(Vehicle vehicle);
        public void RemoveVehicle(SpotPosition spotPosition);
    }
}