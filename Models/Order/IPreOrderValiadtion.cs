using ParkingGarage.Models.Vechiles;
using ParkingGarage.Models.Order;

namespace ParkingGarage.Models.Order
{
    public interface IPreOrderValidaton
    {
        public bool PreOrderValidate(Vechile vechile);
      
            
            
    }
}