using System;
using System.Text.Json.Serialization;

namespace BusinessManagerApp
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(HourlyEmployee), "hourly")]
    [JsonDerivedType(typeof(PerformanceEmployee), "performance")]
    public abstract class Employee : BusinessEntity
    {
        private double _hoursWorked;
        private string _name;

        public double HoursWorked
        {
            get { return _hoursWorked; }
            private set { _hoursWorked = value; }
        }

        public new string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                base.Name = value;
            }
        }

        protected Employee()
        {
            _hoursWorked = 0.0;
            _name = string.Empty;
        }

        protected Employee(string name) : base(name)
        {
            _name = name;
            _hoursWorked = 0.0;
        }

        public void LogHours(double hours)
        {
            if (hours < 0.0)
            {
                throw new ArgumentException("Hours worked cannot be negative.");
            }
            _hoursWorked = Math.Round(_hoursWorked + hours, 2);
        }

        public abstract decimal CalculatePay();

        public override string GetSummary()
        {
            return $"Employee: {Name} | Hours: {HoursWorked:F2} | Pay: {CalculatePay():F2}";
        }
    }
}