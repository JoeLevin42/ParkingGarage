using ParkingGarage.Logger;

namespace ParkingGarage.Logger
{
    class ConsoleLogger : ILogger
    {
        public void log(string promt)
        {
            Console.WriteLine(promt);
        }
    }
}