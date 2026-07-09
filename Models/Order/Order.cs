using ParkingGarage.Models.Enums;
using ParkingGarage.Models.Vechiles;

namespace ParkingGarage.Models.Order
{
    public class Order
    {
      
        public int VehcileId { get; set; } //carId
        public string VechileType { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public DateTime? EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }
        public string? RejectionReason {get;set; }

        public Order(int vechileId , string vechileType, OrderStatus orderStatus)
        {
            VehcileId = vechileId;
            VechileType = vechileType;
            OrderStatus = orderStatus;
        }

        


       
    }
}