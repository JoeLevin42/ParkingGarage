using ParkingGarage.Models.Vechiles;

namespace ParkingGarage.Models.Vechiles
{
    public class Motorcyle : Vechile
    {
        public Motorcyle(string id)
            : base(id) { Rate = 7; }

        public override string GetType()
            => "Motorcyle";
        public override int GetRate()
           => Rate;
    }
}