using ParkingGarage.Models.Vechiles;
using ParkingGarage.Models.Order;

namespace ParkingGarage.Storage
{
    public class OrderRepository
    {
        private List<Order> _orderRepository = new List<Order>();


        public void AddToRepo(Order obj)
        {
            _orderRepository.Add(obj);
        }

        public Order GetOrderById(string id)
        {
            foreach (Order order in _orderRepository)
            {
                if (order.VehcileId == id)
                {
                    return order;
                }
            }
            return null; //need to handle this;
        }

        
    }

      
}
