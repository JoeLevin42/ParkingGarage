using ParkingGarage.Models.Enums;
using ParkingGarage.Models.Vechiles;

namespace ParkingGarage.Models.Order
{
    public class Order
    {
      
        public string VehcileId { get; set; } //carId
        public string VechileType { get; set; }
        public int HourRate { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public DateTime EntryTime { get; set; }
        public DateTime ExitTime { get; set; }
       

        public Order(string vechileId , string vechileType, int hourRate, OrderStatus orderStatus)
        {
            VehcileId = vechileId;
            VechileType = vechileType;
            HourRate = hourRate;
            OrderStatus = orderStatus;
        }

        public override string ToString()
        {
            return $" VechileId : {VehcileId}\n" +
                   $" VechileType : {VechileType}\n" +
                   $" HourRate : {HourRate}\n" +
                   $" OrderStatus : {OrderStatus}\n";

        }
        


       
    }
}