namespace OOBasicsDemo_v3
{
    /// <summary>
    /// Employee represents the main domain component in this demo.
    ///
    /// In v2:
    /// Employee depended directly on TimeSheet.
    ///
    /// In v3:
    /// Employee depends on ITimeSheet.
    ///
    /// This is the key design improvement:
    /// Employee now depends on an abstraction, not on a concrete implementation.
    ///
    /// UML-like view:
    /// Employee --> ITimeSheet
    /// TimeSheet --realizes--> ITimeSheet
    /// </summary>
    public class Employee
    {
        // State / attributes
        private readonly string name;
        private readonly string username;
        private Location currentLocation;
        private string phoneNumber;

        // Dependency on abstraction, not concrete class.
        private readonly ITimeSheet timeSheet;

        /// <summary>
        /// Parameterized constructor.
        ///
        /// Notice that ITimeSheet is injected from outside.
        /// This is a simple form of Dependency Injection.
        /// </summary>
        public Employee(
            string name,
            string username,
            Location currentLocation,
            string phoneNumber,
            ITimeSheet timeSheet)
        {
            this.name = name;
            this.username = username;
            this.currentLocation = currentLocation;
            this.phoneNumber = phoneNumber;
            this.timeSheet = timeSheet;
        }

        /// <summary>
        /// Default constructor for basic object creation demonstration.
        ///
        /// This constructor creates a default TimeSheet internally only for
        /// beginner-friendly demonstration. In more advanced CBD style,
        /// we usually prefer injecting dependencies from outside.
        /// </summary>
        public Employee()
            : this(
                  "Unknown Employee",
                  "unknown",
                  new Location("Not Assigned"),
                  "N/A",
                  new TimeSheet())
        {
        }

        /// <summary>
        /// Changes the employee's location.
        ///
        /// This demonstrates changing object state through behavior.
        /// </summary>
        public void Move(Location newLocation)
        {
            currentLocation = newLocation;
        }

        /// <summary>
        /// Returns the employee email.
        ///
        /// This is a request message because it returns information.
        /// </summary>
        public string Email()
        {
            return username + "@example.com";
        }

        /// <summary>
        /// Records overtime hours.
        ///
        /// In v2, this method received or used TimeSheet directly.
        /// In v3, it uses ITimeSheet through the injected dependency.
        ///
        /// Sequence idea:
        /// Program -> Employee.RecordOvertime(hours)
        /// Employee -> ITimeSheet.AddEntry(name, hours)
        /// TimeSheet -> Console.WriteLine(...)
        /// </summary>
        public void RecordOvertime(int hours)
        {
            timeSheet.AddEntry(name, hours);
        }

        /// <summary>
        /// Returns a summary of the employee's current state.
        /// </summary>
        public string GetSummary()
        {
            return $"Name: {name}, Username: {username}, Location: {currentLocation.GetName()}, Phone: {phoneNumber}";
        }
    }
}
