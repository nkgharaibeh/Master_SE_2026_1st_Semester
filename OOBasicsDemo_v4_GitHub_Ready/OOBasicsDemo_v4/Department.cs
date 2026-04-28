using System;
using System.Collections.Generic;

namespace OOBasicsDemo_v4
{
    /// <summary>
    /// Demonstrates inheritance polymorphism by storing EmployeeBase references.
    /// </summary>
    public class Department
    {
        private readonly string name;
        private readonly List<EmployeeBase> employees;

        public Department(string name)
        {
            this.name = name;
            employees = new List<EmployeeBase>();
        }

        public void AddEmployee(EmployeeBase employee)
        {
            employees.Add(employee);
        }

        public void PrintEmployees()
        {
            Console.WriteLine($"Department: {name}");
            Console.WriteLine("Employees:");

            foreach (EmployeeBase employee in employees)
            {
                Console.WriteLine(employee.GetSummary());
                employee.DescribePaymentType();
            }
        }
    }
}
