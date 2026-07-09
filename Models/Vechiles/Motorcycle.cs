using ParkingGarage.Models.Vechiles;

namespace ParkingGarage.Models.Vechiles
{
    public class Motorcyle : Vechile
    {
        public Motorcyle(int id)
            : base(id) { }

        public override string GetType()
            => "Motorcyle";
    }
}