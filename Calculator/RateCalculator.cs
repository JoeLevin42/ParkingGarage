using ParkingGarage.Models.Enums;
using ParkingGarage.Models.Vechiles;
using ParkingGarage.Models.Order;


namespace ParkingGarage.Calculator
{
    public class RateCalculator
    {
        
        public int Calc(DateTime start , DateTime end , int rate)
        {
            TimeSpan price = end - start;
            int roundHours = (int)Math.Ceiling((price).TotalHours);

            return roundHours * rate;
        }

    }
}
