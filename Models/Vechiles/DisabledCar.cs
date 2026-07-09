using ParkingGarage.Models.Vechiles;

namespace ParkingGarage.Models.Vechiles
{
    public class DisabledCar : Vechile
    {
        public DisabledCar(int id)
            : base(id) { }

        public override string GetType()
            => "DisabledCar";
    }
}