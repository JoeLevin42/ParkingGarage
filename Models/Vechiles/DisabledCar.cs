using ParkingGarage.Models.Vechiles;

namespace ParkingGarage.Models.Vechiles
{
    public class DisabledCar : Vechile
    {
        public DisabledCar(string id)
            : base(id) { Rate = 10; }

        public override string GetType()
            => "DisabledCar";
        public override int GetRate()
           => Rate;
    }
}