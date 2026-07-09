using ParkingGarage.Models.Order;
using ParkingGarage.Models.Enums;
using ParkingGarage.Models.Vechiles;
using ParkingGarage.Logger;
using ParkingGarage.Storage;
using ParkingGarage.PaymentsMethod;
using ParkingGarage.Calculator;

namespace ParkingGarage.SystemManager.ParkingManager
{
    public class ParkingManager
    {
        ConsoleLogger logger = new ConsoleLogger();
        OrderRepository orderRepo = new OrderRepository();
        PreOrderValidation preOrderValidator = new PreOrderValidation();
        CashPayment cash = new CashPayment();
        CreditCardPayment creditCard =  new CreditCardPayment();
        RateCalculator rateCalculator = new RateCalculator();

        public void NewPreOrder(Vechile vehcile)
        {
            if (preOrderValidator.PreOrderValidate(vehcile))
            {
                Order newOrder = new Order(vehcile.Id, vehcile.GetType(), vehcile.GetRate(), OrderStatus.PreOrder);
                logger.log("New PreOrder has been made");
                orderRepo.AddToRepo(newOrder);
            }

        }

        public void EntryWithPreOrder(string orderId)
        {
            Order? orderObj = orderRepo.GetOrderById(orderId); //can be null
            if (orderObj == null)
            {
                logger.log("The order not found cant enter!");
            }
            orderObj.EntryTime = DateTime.Now;
            orderObj.OrderStatus = OrderStatus.Parking;
            logger.log($"The order found and the car successfully enter to the garage at {orderObj.EntryTime}");
        }   
                

            

        public void NewOrderEntry(Vechile vehcile)
        {
            Order newOrder = new Order(vehcile.Id, vehcile.GetType(), vehcile.GetRate(),OrderStatus.New );
            logger.log("The order created");


            logger.log("Gate Opens");
            newOrder.EntryTime = DateTime.Now;
            newOrder.OrderStatus = OrderStatus.Parking;
            logger.log("The vechile is in the parking garage");
            //add to parking repository
            orderRepo.AddToRepo(newOrder);


        }
          



        public bool ExitFromGarage(string id , IPayable payment)
        {
            Order? orderObj = orderRepo.GetOrderById(id); // can be null
            if (orderObj == null)
            {
                return false;
            }

            int amountToPay = rateCalculator.Calc((DateTime)orderObj.EntryTime, (DateTime)orderObj.ExitTime, orderObj.HourRate);

            logger.log($"This is the amount to pay : {amountToPay}");
            bool isPayed = payment.Pay();
            if (isPayed)
            {
                orderObj.OrderStatus = OrderStatus.Finished;
                logger.log("The payment has been accepted!");
            }

            logger.log("The vechile exited from the garage");

            return true;
        }

        
        public void GetAllOrders() 
        { }
    }
}