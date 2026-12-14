using System;

namespace BusinessManagerApp
{
    public class Client : BusinessEntity
    {
        private decimal _amountOwed;

        public decimal AmountOwed
        {
            get { return _amountOwed; }
            private set { _amountOwed = value; }
        }

        public Client()
        {
            _amountOwed = 0m;
        }

        public Client(string name, decimal initialAmountOwed = 0m) : base(name)
        {
            SetAmountOwed(initialAmountOwed);
        }

        public void SetAmountOwed(decimal amount)
        {
            if (amount < 0m)
            {
                throw new ArgumentException("Amount owed cannot be negative.");
            }
            _amountOwed = Math.Round(amount, 2);
        }

        public void AddCharge(decimal amount)
        {
            if (amount < 0m)
            {
                throw new ArgumentException("Charge cannot be negative.");
            }
            _amountOwed = Math.Round(_amountOwed + amount, 2);
        }

        public void RecordPayment(decimal amount)
        {
            if (amount < 0m)
            {
                throw new ArgumentException("Payment cannot be negative.");
            }
            decimal updated = _amountOwed - amount;
            _amountOwed = Math.Round(updated < 0m ? 0m : updated, 2);
        }

        public override string GetSummary()
        {
            return $"Client: {Name} | Owed: ${AmountOwed:F2}";
        }
    }
}