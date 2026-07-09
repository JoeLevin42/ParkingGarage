using ParkingGarage.Validation;


namespace ParkingGarage.Validation
{
    public class IpnutValidator : IValidator
    {

        public bool ValidateTime(DateTime start , DateTime finish)
        {
            if (finish < start)
            {
                return false;
                throw new ArgumentException("The exit time can be before the start time");
            }
            return true;
        }

        public bool ValidateField(string field)
        {
            if (string.IsNullOrWhiteSpace(field))
            {
                return false;
                throw new ArgumentException("The field cannot be empty!");
            }
            return true;
        }

        public bool Validate() // need to check
        {
            return true;
        }
    }
}