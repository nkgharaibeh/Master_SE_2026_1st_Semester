namespace OOBasicsDemo_v4
{
    /// <summary>
    /// Abstract base class for inheritance demo.
    /// </summary>
    public abstract class EmployeeBase
    {
        protected readonly string name;
        protected readonly string username;
        protected Location currentLocation;

        protected EmployeeBase(string name, string username, Location currentLocation)
        {
            this.name = name;
            this.username = username;
            this.currentLocation = currentLocation;
        }

        public void Move(Location newLocation)
        {
            currentLocation = newLocation;
        }

        public virtual string Email()
        {
            return username + "@employee.example.com";
        }

        public abstract void DescribePaymentType();

        public string GetSummary()
        {
            return $"Name: {name}, Username: {username}, Location: {currentLocation.GetName()}, Email: {Email()}";
        }
    }
}
