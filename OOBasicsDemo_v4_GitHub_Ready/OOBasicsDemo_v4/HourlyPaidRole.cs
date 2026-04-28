using System;

namespace OOBasicsDemo_v4
{
    public class HourlyPaidRole : IEmployeeRole
    {
        public string RoleName => "Hourly Paid Role";

        public string BuildEmail(string username)
        {
            return username + "@hourly.example.com";
        }

        public void PerformRoleAction(string employeeName)
        {
            Console.WriteLine($"{employeeName} records time worked per hour.");
        }

        public void RecordTime(string employeeName, int hours)
        {
            Console.WriteLine($"{employeeName} recorded {hours} working hour(s).");
        }
    }
}
