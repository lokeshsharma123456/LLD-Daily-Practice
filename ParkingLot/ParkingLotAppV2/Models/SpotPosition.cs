namespace ParkingLotAppV2
{
    public class SpotPosition
    {
        public int floorIndex { get; set; }
        public int spotIndex { get; set; }

        public SpotPosition(int floorIndex, int spotIndex)
        {
            this.floorIndex = floorIndex;
            this.spotIndex = spotIndex;
        }
    }
}