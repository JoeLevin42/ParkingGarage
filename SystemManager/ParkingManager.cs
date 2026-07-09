using ParkingGarage.Models.Order;
using ParkingGarage.Models.Enums;
using ParkingGarage.Models.Vechiles;
using ParkingGarage.Logger;
using ParkingGarage.Storage;
using ParkingGarage.PaymentsMethod;

namespace ParkingGarage.SystemManager.ParkingManager
{
    public class ParkingManager
    {
        ConsoleLogger logger = new ConsoleLogger();
        OrderRepository orderRepo = new OrderRepository();
        PreOrderValidation preOrderValidator = new PreOrderValidation();
        CashPayment cash = new CashPayment();
        CreditCardPayment creditCard =  new CreditCardPayment();

        public void NewPreOrder(Vechile vehcile)
        {
            if (preOrderValidator.PreOrderValidate(vehcile))
            {
                Order newOrder = new Order(vehcile.Id, vehcile.GetType(), OrderStatus.PreOrder);
                logger.log("New PreOrder has been made");
                orderRepo.AddToRepo(newOrder);
            }

        }

        public void EntryWithPreOrder(int orderId)
        {
            Order? orderObj = orderRepo.GetOrderById(orderId); //can be null
            if (orderObj == null)
            {
                logger.log("The order not found cant enter!");
            }
            orderObj.EntryTime = DateTime.Now;
            orderObj.OrderStatus = OrderStatus.Parking;
        }   
                

            

        public void NewOrderEntry(Vechile vehcile)
        {
            Order newOrder = new Order(vehcile.Id, vehcile.GetType(), OrderStatus.New);
            logger.log("The order created");


            logger.log("Gate Opens");
            newOrder.EntryTime = DateTime.Now;
            newOrder.OrderStatus = OrderStatus.Parking;
            logger.log("The vechile is in the parking garage");
            //add to parking repository
            orderRepo.AddToRepo(newOrder);


        }
          



        public void ExitFromGarage(int id , IPayable payment)
        {
            Order? orderObj = orderRepo.GetOrderById(id); // can be null

            bool isPayed = payment.Pay();
            if (isPayed)
            {
                orderObj.OrderStatus = OrderStatus.Finished;
                logger.log("The payment has been accepted!");
            }

            logger.log("The vechile exited from the garage");
            
        }

        public void GetAllOrders() 
        { }
    }
}