namespace ParkingLotAppV2
{
    public class Vehicle
    {
        public string LicensePlateID { get; }
        public VehicleType Type { get; }

        public Vehicle(string licensePlateID, VehicleType type)
        {
            LicensePlateID = licensePlateID;
            Type = type;
        }
    }
}