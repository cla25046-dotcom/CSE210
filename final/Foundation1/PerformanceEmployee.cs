using System;

namespace BusinessManagerApp
{
    public class PerformanceEmployee : Employee
    {
        private decimal _basePay;
        private decimal _bonusPerHour;

        public decimal BasePay
        {
            get { return _basePay; }
            private set { _basePay = value; }
        }

        public decimal BonusPerHour
        {
            get { return _bonusPerHour; }
            private set { _bonusPerHour = value; }
        }

        public PerformanceEmployee()
        {
            _basePay = 0m;
            _bonusPerHour = 0m;
        }

        public PerformanceEmployee(string name, decimal basePay, decimal bonusPerHour) : base(name)
        {
            UpdateCompensation(basePay, bonusPerHour);
        }

        public void UpdateCompensation(decimal basePay, decimal bonusPerHour)
        {
            if (basePay < 0m || bonusPerHour < 0m)
            {
                throw new ArgumentException("Base pay and bonus per hour cannot be negative.");
            }
            _basePay = Math.Round(basePay, 2);
            _bonusPerHour = Math.Round(bonusPerHour, 2);
        }

        public override decimal CalculatePay()
        {
            decimal hoursAsDecimal = Convert.ToDecimal(HoursWorked);
            return Math.Round(_basePay + (hoursAsDecimal * _bonusPerHour), 2);
        }

        public override string GetSummary()
        {
            return $"Performance Employee: {Name} | Base: ${_basePay:F2} | Bonus/Hr: ${_bonusPerHour:F2} | Hours: {HoursWorked:F2} | Pay: ${CalculatePay():F2}";
        }
    }
}