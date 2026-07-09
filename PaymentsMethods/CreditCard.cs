using ParkingGarage.PaymentsMethod;


namespace ParkingGarage.PaymentsMethod
{
    public class CreditCardPayment : IPayable
    {

        public bool Pay() { return true; }
    }
}