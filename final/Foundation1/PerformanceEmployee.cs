using System;

namespace MultiBusinessTracker
{
    // Polymorphism: base + per-hour bonus implementation
    public class PerformanceEmployee : Employee
    {
        public decimal BasePay { get; private set; }
        public decimal BonusPerHour { get; private set; }

        public PerformanceEmployee(string name, decimal basePay, decimal bonusPerHour, double hoursWorked = 0)
            : base(name, hoursWorked) { }

        public void UpdateCompensation(decimal basePay, decimal bonusPerHour) { }

        public override decimal CalculatePay() => throw new NotImplementedException();
    }
}