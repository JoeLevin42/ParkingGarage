

namespace ParkingGarage.PaymentsMethod
{
   public class CashPayment : IPayable
    {

        public bool Pay() { return true; }
    }
}