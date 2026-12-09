using System;
using System.Collections.Generic;

namespace MultiBusinessTracker
{
    // Encapsulation: scoped clients, employees, and totals for one business
    public class Business
    {
        private readonly List<Client> _clients = new();
        private readonly List<Employee> _employees = new();

        public string BusinessName { get; private set; }
        public IReadOnlyList<Client> Clients => _clients.AsReadOnly();
        public IReadOnlyList<Employee> Employees => _employees.AsReadOnly();

        public Business(string businessName) { }

        public void RenameBusiness(string newName) { }
        public Client AddClient(string name, decimal initialAmountOwed = 0m) => throw new NotImplementedException();
        public void AddEmployee(Employee employee) { }
        public decimal GetTotalClientReceivables() => throw new NotImplementedException();
        public decimal GetTotalEmployeePayroll() => throw new NotImplementedException();
    }
}