using System;
using System.Collections.Generic;

namespace BusinessManagerApp
{
    public class Business
    {
        private string _businessName;
        private List<Client> _clients;
        private List<Employee> _employees;

        public string BusinessName
        {
            get { return _businessName; }
            set { _businessName = value; }
        }

        public List<Client> Clients
        {
            get { return _clients; }
            set { _clients = value; }
        }

        public List<Employee> Employees
        {
            get { return _employees; }
            set { _employees = value; }
        }

        public Business()
        {
            _businessName = string.Empty;
            _clients = new List<Client>();
            _employees = new List<Employee>();
        }

        public Business(string businessName)
        {
            _businessName = businessName;
            _clients = new List<Client>();
            _employees = new List<Employee>();
        }

        public void AddClient(Client client)
        {
            if (client == null)
            {
                throw new ArgumentNullException(nameof(client));
            }
            _clients.Add(client);
        }

        public void AddEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }
            _employees.Add(employee);
        }

        public decimal GetTotalClientReceivables()
        {
            decimal total = 0m;
            foreach (Client client in _clients)
            {
                total += client.AmountOwed;
            }
            return Math.Round(total, 2);
        }

        public decimal GetTotalEmployeePayroll()
        {
            decimal total = 0m;
            foreach (Employee employee in _employees)
            {
                total += employee.CalculatePay();
            }
            return Math.Round(total, 2);
        }
    }
}