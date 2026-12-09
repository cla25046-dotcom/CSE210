using System;

namespace MultiBusinessTracker
{
    // Inheritance & Encapsulation: client balance tracking
    public class Client : BusinessEntity
    {
        private decimal _amountOwed;
        public decimal AmountOwed => _amountOwed;

        public Client(string name, decimal initialAmountOwed = 0m) : base(name) { }

        public void SetAmountOwed(decimal newAmount) { }
        public void AddCharge(decimal charge) { }
        public void RecordPayment(decimal payment) { }

        public override string GetSummary() => throw new NotImplementedException();
    }
}