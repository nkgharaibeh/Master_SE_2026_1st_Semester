using System;
using System.Collections.Generic;

namespace OOBasicsDemo_v3
{
    /// <summary>
    /// Department demonstrates a collection of Employee objects.
    ///
    /// OOP relationship:
    /// Department has-a collection of Employees.
    ///
    /// CBD interpretation:
    /// Department is a higher-level component that aggregates
    /// multiple Employee components.
    /// </summary>
    public class Department
    {
        private readonly string name;
        private readonly List<Employee> employees;

        public Department(string name)
        {
            this.name = name;
            employees = new List<Employee>();
        }

        public void AddEmployee(Employee employee)
        {
            employees.Add(employee);
        }

        public void PrintEmployees()
        {
            Console.WriteLine($"Department: {name}");
            Console.WriteLine("Employees:");

            foreach (Employee employee in employees)
            {
                Console.WriteLine(employee.GetSummary());
            }
        }
    }
}
