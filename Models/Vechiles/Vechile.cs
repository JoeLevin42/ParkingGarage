
namespace ParkingGarage.Models.Vechiles
{
    public abstract class Vechile
    {
        public string Id { get; }
        public int Rate { get; set; }
        protected Vechile(string id)
        {
            Id = id;
           
        }

        public abstract string GetType();
        public abstract int GetRate();
    }
}