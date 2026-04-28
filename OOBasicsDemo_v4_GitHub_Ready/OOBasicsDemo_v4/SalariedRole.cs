using System;

namespace OOBasicsDemo_v4
{
    public class SalariedRole : IEmployeeRole
    {
        public string RoleName => "Salaried Role";

        public string BuildEmail(string username)
        {
            return username + "@salary.example.com";
        }

        public void PerformRoleAction(string employeeName)
        {
            Console.WriteLine($"{employeeName} receives a monthly salary.");
        }

        public void PayIncrement(string employeeName)
        {
            Console.WriteLine($"{employeeName} received a salaried pay increment.");
        }
    }
}
