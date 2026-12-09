using System;

namespace MultiBusinessTracker
{
    // Polymorphism: hourly pay implementation
    public class HourlyEmployee : Employee
    {
        public decimal HourlyRate { get; private set; }

        public HourlyEmployee(string name, decimal hourlyRate, double hoursWorked = 0)
            : base(name, hoursWorked) { }

        public void UpdateHourlyRate(decimal newRate) { }

        public override decimal CalculatePay() => throw new NotImplementedException();
    }
}