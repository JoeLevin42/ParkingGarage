
namespace ParkingGarage.Models.Vechiles
{
    public abstract class Vechile
    {
        public int Id { get; }

        protected Vechile(int id)
        {
            Id = id;        
        }

        public abstract string GetType();
    }
}