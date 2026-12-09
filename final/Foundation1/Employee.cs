using System;

namespace MultiBusinessTracker
{
    // Inheritance & Abstraction: shared hours + polymorphic pay calculation
    public abstract class Employee : BusinessEntity
    {
        private double _hoursWorked;
        public double HoursWorked => _hoursWorked;

        protected Employee(string name, double hoursWorked = 0) : base(name) { }

        public void SetHoursWorked(double hours) { }
        public void LogHours(double additionalHours) { }
        public void ResetHours() { }

        public abstract decimal CalculatePay();

        public override string GetSummary() => throw new NotImplementedException();
    }
}