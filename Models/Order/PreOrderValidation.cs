using ParkingGarage.Models.Order;
using ParkingGarage.Models.Vechiles;

namespace ParkingGarage.Models.Order
{
   public class PreOrderValidation : IPreOrderValidaton
    {
        public bool PreOrderValidate(Vechile vechile)
            //Thsi si will be validate late in the injection not her its again DIP!!
        { 
             string[] allowedToPreOrder = { "Car", "DisabledCar" };

            if (allowedToPreOrder.Contains(vechile.GetType())) { return true; }
            else { return false; }
        }

       



      
    }
}