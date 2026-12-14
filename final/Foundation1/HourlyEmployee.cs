using System;

namespace BusinessManagerApp
{
    public class HourlyEmployee : Employee
    {
        private decimal _hourlyRate;

        public decimal HourlyRate
        {
            get { return _hourlyRate; }
            private set { _hourlyRate = value; }
        }

        public HourlyEmployee()
        {
            _hourlyRate = 0m;
        }

        public HourlyEmployee(string name, decimal hourlyRate) : base(name)
        {
            UpdateHourlyRate(hourlyRate);
        }

        public void UpdateHourlyRate(decimal newRate)
        {
            if (newRate < 0m)
            {
                throw new ArgumentException("Hourly rate cannot be negative.");
            }
            _hourlyRate = Math.Round(newRate, 2);
        }

        public override decimal CalculatePay()
        {
            decimal hoursAsDecimal = Convert.ToDecimal(HoursWorked);
            return Math.Round(hoursAsDecimal * _hourlyRate, 2);
        }

        public override string GetSummary()
        {
            return $"Hourly Employee: {Name} | Rate: ${_hourlyRate:F2}/hr | Hours: {HoursWorked:F2} | Pay: ${CalculatePay():F2}";
        }
    }
}