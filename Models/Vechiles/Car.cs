using ParkingGarage.Models.Vechiles;

namespace ParkingGarage.Models.Vechiles
{
    public class Car : Vechile
    {
        public Car(int id)
            : base(id) { }

        public override string GetType()
            => "Car";
    }
}