namespace ParkingLotAppV2
{
    public class SpotStrategy
    {
        public int BikeSpotCount { get; private set; }
        public int CarSpotCount { get; private set; }
        public int TruckSpotCount { get; private set; }

        public SpotStrategy(int bikeSpotCount, int carSpotCount, int truckSpotCount)
        {
            BikeSpotCount = bikeSpotCount;
            CarSpotCount = carSpotCount;
            TruckSpotCount = truckSpotCount;
        }
    }
}