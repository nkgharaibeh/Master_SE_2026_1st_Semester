using System;

namespace OOBasicsDemo_v4
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== OOBasicsDemo_v4 ===");
            Console.WriteLine("Interfaces, Polymorphism, Inheritance, and Composition");
            Console.WriteLine();

            DemonstrateInterfacePolymorphism();
            DemonstrateInheritancePolymorphism();
            DemonstrateCompositionInsteadOfInheritance();

            Console.WriteLine();
            Console.WriteLine("Program finished successfully.");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        private static void DemonstrateInterfacePolymorphism()
        {
            Console.WriteLine("=== Part 1: Interface Polymorphism ===");

            ITimeSheet databaseSheet = new DatabaseTimeSheet();
            ITimeSheet fileSheet = new FileTimeSheet();

            databaseSheet.AddEntry("Susan Brown", 3);
            fileSheet.AddEntry("Michael Jones", 5);

            Console.WriteLine("Same interface, different implementations.");
            Console.WriteLine();
        }

        private static void DemonstrateInheritancePolymorphism()
        {
            Console.WriteLine("=== Part 2: Inheritance Polymorphism ===");

            Location irbidOffice = new Location("Irbid Campus");

            EmployeeBase salaried = new SalariedEmployee("Susan Brown", "sbrown", irbidOffice, 4);
            EmployeeBase hourly = new HourlyPaidEmployee("Michael Jones", "mjones", irbidOffice);

            Department department = new Department("Software Engineering");

            department.AddEmployee(salaried);
            department.AddEmployee(hourly);

            department.PrintEmployees();

            Console.WriteLine();
            Console.WriteLine("Department stores EmployeeBase references.");
            Console.WriteLine("Runtime objects may be SalariedEmployee or HourlyPaidEmployee.");
            Console.WriteLine();
        }

        private static void DemonstrateCompositionInsteadOfInheritance()
        {
            Console.WriteLine("=== Part 3: Composition Instead of Inheritance ===");

            Location irbidOffice = new Location("Irbid Campus");

            IEmployeeRole salariedRole = new SalariedRole();
            IEmployeeRole hourlyRole = new HourlyPaidRole();

            Employee susan = new Employee(
                "Susan Brown",
                "sbrown",
                irbidOffice,
                "0790000001",
                salariedRole);

            Console.WriteLine("Before role change:");
            Console.WriteLine(susan.GetSummary());
            Console.WriteLine(susan.Email());
            susan.PerformRoleAction();

            Console.WriteLine();

            Console.WriteLine("Changing Susan's role at runtime...");
            susan.ChangeRole(hourlyRole);

            Console.WriteLine("After role change:");
            Console.WriteLine(susan.GetSummary());
            Console.WriteLine(susan.Email());
            susan.PerformRoleAction();

            Console.WriteLine();
            Console.WriteLine("Composition keeps the same Employee object but changes its role.");
            Console.WriteLine("This is more flexible than modeling changing roles using inheritance.");
            Console.WriteLine();
        }
    }
}
