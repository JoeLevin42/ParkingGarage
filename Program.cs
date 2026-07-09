using ParkingGarage.Models.Order;
using ParkingGarage.Models.Enums;
using ParkingGarage.Models.Vechiles;
using ParkingGarage.Logger;
using ParkingGarage.Storage;
using ParkingGarage.PaymentsMethod;
using ParkingGarage.Calculator;
using ParkingGarage.SystemManager.ParkingManager;


namespace Program
{
    public class ProgramRun
    {
        static ParkingManager parkingMng = new ParkingManager();

        static Vechile ChooseCar()
        {
            Console.WriteLine("Hello welcome to parking garage! please choose you car");
            Console.WriteLine("Plase Choose you Vechile:");
            Console.WriteLine("Press 1 for Regular Car");
            Console.WriteLine("Press 2 for Motorcycle");
            Console.WriteLine("Press 3 for Disable Car");
            Console.WriteLine("Press 4 for Get Another Options");
            string vechileChoice = Console.ReadLine();
            Vechile selectedVechile = null;
            switch (vechileChoice)
            {

                case "1":
                    Console.WriteLine("Enter Vechile ID");
                    Vechile newCar = new Car(Console.ReadLine());
                    selectedVechile = newCar;
                    Console.WriteLine("The Car Selected!");
                    break;
                case "2":
                    Console.WriteLine("Enter Vechile ID");
                    Vechile newMotor = new Motorcyle(Console.ReadLine());
                    selectedVechile = newMotor;
                    Console.WriteLine("The motorcycle Selected!");
                    break;
                case "3":
                    Console.WriteLine("Enter Vechile ID");
                    Vechile newDisabledCar = new DisabledCar(Console.ReadLine());
                    selectedVechile = newDisabledCar;
                    Console.WriteLine("The Disable-Car Selected!");
                    break;
                case "4":
                    selectedVechile = null;
                    break;


            }

            return selectedVechile;
        }

        static void MenuForVechile()
        {

            bool isRun = true;
            while (isRun)
            {
                try {
                    Vechile selectedVechile = ChooseCar();

                    Console.WriteLine("Hello welcome to the garage System! Choose you option");
                    Console.WriteLine("Press 1 : for New Pre Order");
                    Console.WriteLine("Press 2 : for enter with exists order");
                    Console.WriteLine("Press 3 : for enter with new order");
                    Console.WriteLine("Press 4 : for Exit From garage");
                    Console.WriteLine("Press 5 : for choose another Vechile");
                    Console.WriteLine("Press 6 : for exit the program");
                    string userChoice = Console.ReadLine();


                    switch (userChoice)
                    {
                        case "1":
                            if (selectedVechile == null)
                            {
                                Console.WriteLine("You cant create order because you didnt choosed vehcile");
                                break;
                            }
                            parkingMng.NewPreOrder(selectedVechile);
                            break;



                        case "2":

                            Console.WriteLine("Please enter order id");
                            string orderId = Console.ReadLine();
                            parkingMng.EntryWithPreOrder(orderId);
                            break;
                        case "3":
                            if (selectedVechile == null)
                            {
                                Console.WriteLine("You cant create order because you didnt choosed vehcile");
                                break;
                            }
                            parkingMng.NewOrderEntry(selectedVechile);
                            break;
                        case "4":

                            Console.WriteLine("Please choose you payment");
                            Console.WriteLine("press 1 for Cash");
                            Console.WriteLine("Press 2 for Credit Card");
                            string paymentChoise = Console.ReadLine();
                            IPayable Payment;
                            switch (paymentChoise)
                            {
                                case "1":
                                    Payment = new CashPayment();
                                    break;
                                case "2":
                                    Payment = new CreditCardPayment();
                                    break;
                                default:
                                    Payment = new CashPayment(); // This is the default
                                    break;
                            }
                            Console.WriteLine("please Enter the Vechile ID");
                            string VechileId = Console.ReadLine();
                            if (!parkingMng.ExitFromGarage(VechileId, Payment))
                            {
                                Console.WriteLine("The Car Not Found!");
                            }
                            ;
                            break;

                        case "5":
                            ChooseCar();
                            break;
                        case "6":
                            break;

                    }
                }

                catch (Exception ex)
                {
                    Console.WriteLine($"{ex.Message}");
                }




            }

        }
    
            
        static void Main()
        {
            MenuForVechile();
        }




            

    }
  
}
