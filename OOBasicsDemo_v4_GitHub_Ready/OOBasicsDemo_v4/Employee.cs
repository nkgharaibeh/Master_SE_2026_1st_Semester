namespace OOBasicsDemo_v4
{
    /// <summary>
    /// Stable Employee entity used for composition.
    /// Role can change at runtime while Employee remains the same object.
    /// </summary>
    public class Employee
    {
        private readonly string name;
        private readonly string username;
        private Location currentLocation;
        private string phoneNumber;
        private IEmployeeRole role;

        public Employee(string name, string username, Location currentLocation, string phoneNumber, IEmployeeRole role)
        {
            this.name = name;
            this.username = username;
            this.currentLocation = currentLocation;
            this.phoneNumber = phoneNumber;
            this.role = role;
        }

        public string Name => name;

        public void Move(Location newLocation)
        {
            currentLocation = newLocation;
        }

        public void ChangeRole(IEmployeeRole newRole)
        {
            role = newRole;
        }

        public string Email()
        {
            return role.BuildEmail(username);
        }

        public void PerformRoleAction()
        {
            role.PerformRoleAction(name);
        }

        public string GetSummary()
        {
            return $"Name: {name}, Username: {username}, Location: {currentLocation.GetName()}, Phone: {phoneNumber}, Role: {role.RoleName}";
        }
    }
}
