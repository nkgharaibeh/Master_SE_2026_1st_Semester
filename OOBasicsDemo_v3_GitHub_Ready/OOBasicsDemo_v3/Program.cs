using System;

namespace OOBasicsDemo_v3
{
    /// <summary>
    /// Program contains the Main method.
    ///
    /// Main is the entry point of the console application.
    /// In this example, Program also acts as the composition root:
    /// it creates components and connects them together.
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== OOBasicsDemo_v3 ===");
            Console.WriteLine("From OOP Classes to Component-Based Design");
            Console.WriteLine();

            // Create shared locations.
            Location irbidOffice = new Location("Irbid Campus");
            Location ammanOffice = new Location("Amman Branch");

            // Create concrete implementation but store it in an interface reference.
            // This is the core CBD/SOLID idea in the example.
            ITimeSheet timeSheet = new TimeSheet();

            // Inject ITimeSheet into Employee through constructor.
            // Employee does not create TimeSheet itself.
            // Instead, Program supplies the dependency from outside.
            Employee emp1 = new Employee("Susan Brown", "sbrown", irbidOffice, "0790000001", timeSheet);
            Employee emp2 = new Employee("Michael Jones", "mjones", irbidOffice, "0790000002", timeSheet);
            Employee emp3 = new Employee();

            Department softwareDepartment = new Department("Software Engineering");

            softwareDepartment.AddEmployee(emp1);
            softwareDepartment.AddEmployee(emp2);
            softwareDepartment.AddEmployee(emp3);

            Console.WriteLine("=== Employee Information ===");
            Console.WriteLine(emp1.GetSummary());
            Console.WriteLine(emp2.GetSummary());
            Console.WriteLine(emp3.GetSummary());

            Console.WriteLine();
            Console.WriteLine("=== Email Example ===");
            Console.WriteLine(emp1.Email());

            Console.WriteLine();
            Console.WriteLine("=== Move Example ===");
            emp2.Move(ammanOffice);
            Console.WriteLine(emp2.GetSummary());

            Console.WriteLine();
            Console.WriteLine("=== Overtime Example ===");

            // This call goes through ITimeSheet internally.
            // Employee communicates with a contract, not a concrete implementation.
            emp2.RecordOvertime(3);

            Console.WriteLine();
            Console.WriteLine("=== Department Example ===");
            softwareDepartment.PrintEmployees();

            Console.WriteLine();
            Console.WriteLine("Program finished successfully.");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
