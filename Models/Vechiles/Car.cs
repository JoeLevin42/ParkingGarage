using ParkingGarage.Models.Vechiles;

namespace ParkingGarage.Models.Vechiles
{
    public class Car : Vechile
    {
        public Car(string id)
            : base(id) { Rate = 15; }

        public override string GetType()
            => "Car";
        public override int GetRate()
            => Rate;
    }
}