using System;

namespace OOBasicsDemo_v4
{
    /// <summary>
    /// Inheritance example: SalariedEmployee is-a EmployeeBase.
    /// </summary>
    public class SalariedEmployee : EmployeeBase
    {
        private readonly int payGrade;

        public SalariedEmployee(string name, string username, Location currentLocation, int payGrade)
            : base(name, username, currentLocation)
        {
            this.payGrade = payGrade;
        }

        public void PayIncrement()
        {
            Console.WriteLine($"{name} received a pay increment. Current grade: {payGrade}.");
        }

        public override void DescribePaymentType()
        {
            Console.WriteLine($"{name} is paid by monthly salary.");
        }
    }
}
