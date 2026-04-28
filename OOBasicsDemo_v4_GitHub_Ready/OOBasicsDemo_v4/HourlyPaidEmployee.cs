using System;

namespace OOBasicsDemo_v4
{
    /// <summary>
    /// Inheritance example: HourlyPaidEmployee is-a EmployeeBase.
    /// </summary>
    public class HourlyPaidEmployee : EmployeeBase
    {
        public HourlyPaidEmployee(string name, string username, Location currentLocation)
            : base(name, username, currentLocation)
        {
        }

        public void RecordTime(int hours)
        {
            Console.WriteLine($"{name} recorded {hours} working hour(s).");
        }

        public override string Email()
        {
            return username + "@hourly-employee.example.com";
        }

        public override void DescribePaymentType()
        {
            Console.WriteLine($"{name} is paid by the hour.");
        }
    }
}
