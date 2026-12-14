using System;

namespace BusinessManagerApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            BusinessTracker tracker = new BusinessTracker();
            tracker.LoadFromJson();

            Console.Write("Enter the name of the business you are running: ");
            string? inputName = Console.ReadLine();
            string businessName = string.IsNullOrWhiteSpace(inputName) ? "Default Business" : inputName.Trim();

            Business currentBusiness = tracker.GetOrCreateBusiness(businessName);

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine($"=== {currentBusiness.BusinessName} ===");
                Console.WriteLine("1. Add Client");
                Console.WriteLine("2. Charge Client");
                Console.WriteLine("3. Record Client Payment");
                Console.WriteLine("4. Add Hourly Employee");
                Console.WriteLine("5. Add Performance Employee");
                Console.WriteLine("6. Log Employee Hours");
                Console.WriteLine("7. View Summary");
                Console.WriteLine("8. Switch / Create Business");
                Console.WriteLine("9. Save and Exit");
                Console.Write("Select an option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Client name: ");
                        string clientName = Console.ReadLine() ?? string.Empty;
                        Console.Write("Initial amount owed: ");
                        decimal initialOwed = ReadDecimal();
                        Client client = new Client(clientName, initialOwed);
                        currentBusiness.AddClient(client);
                        tracker.SaveToJson();
                        break;

                    case "2":
                        Client? chargeTarget = FindClient(currentBusiness);
                        if (chargeTarget != null)
                        {
                            Console.Write("Charge amount: ");
                            decimal charge = ReadDecimal();
                            chargeTarget.AddCharge(charge);
                            tracker.SaveToJson();
                        }
                        break;

                    case "3":
                        Client? payTarget = FindClient(currentBusiness);
                        if (payTarget != null)
                        {
                            Console.Write("Payment amount: ");
                            decimal payment = ReadDecimal();
                            payTarget.RecordPayment(payment);
                            tracker.SaveToJson();
                        }
                        break;

                    case "4":
                        Console.Write("Hourly employee name: ");
                        string hourlyName = Console.ReadLine() ?? string.Empty;
                        Console.Write("Hourly rate: ");
                        decimal rate = ReadDecimal();
                        HourlyEmployee hourlyEmployee = new HourlyEmployee(hourlyName, rate);
                        currentBusiness.AddEmployee(hourlyEmployee);
                        tracker.SaveToJson();
                        break;

                    case "5":
                        Console.Write("Performance employee name: ");
                        string perfName = Console.ReadLine() ?? string.Empty;
                        Console.Write("Base pay: ");
                        decimal basePay = ReadDecimal();
                        Console.Write("Bonus per hour: ");
                        decimal bonusPerHour = ReadDecimal();
                        PerformanceEmployee perfEmployee = new PerformanceEmployee(perfName, basePay, bonusPerHour);
                        currentBusiness.AddEmployee(perfEmployee);
                        tracker.SaveToJson();
                        break;

                    case "6":
                        Employee? empTarget = FindEmployee(currentBusiness);
                        if (empTarget != null)
                        {
                            Console.Write("Hours worked to log: ");
                            double hours = ReadDouble();
                            empTarget.LogHours(hours);
                            tracker.SaveToJson();
                        }
                        break;

                    case "7":
                        Console.WriteLine("--- Clients ---");
                        foreach (Client c in currentBusiness.Clients)
                        {
                            Console.WriteLine(c.GetSummary());
                        }
                        Console.WriteLine($"Total Client Receivables: ${currentBusiness.GetTotalClientReceivables():F2}");

                        Console.WriteLine("--- Employees ---");
                        foreach (Employee e in currentBusiness.Employees)
                        {
                            Console.WriteLine(e.GetSummary());
                        }
                        Console.WriteLine($"Total Employee Payroll: ${currentBusiness.GetTotalEmployeePayroll():F2}");
                        break;

                    case "8":
                        Console.Write("Enter business name: ");
                        string nextBusinessName = Console.ReadLine() ?? string.Empty;
                        if (!string.IsNullOrWhiteSpace(nextBusinessName))
                        {
                            currentBusiness = tracker.GetOrCreateBusiness(nextBusinessName);
                            tracker.SaveToJson();
                        }
                        break;

                    case "9":
                        tracker.SaveToJson();
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        private static Client? FindClient(Business business)
        {
            Console.Write("Enter client name: ");
            string name = Console.ReadLine() ?? string.Empty;
            foreach (Client client in business.Clients)
            {
                if (string.Equals(client.Name, name.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return client;
                }
            }
            Console.WriteLine("Client not found.");
            return null;
        }

        private static Employee? FindEmployee(Business business)
        {
            Console.Write("Enter employee name: ");
            string name = Console.ReadLine() ?? string.Empty;
            foreach (Employee employee in business.Employees)
            {
                if (string.Equals(employee.Name, name.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return employee;
                }
            }
            Console.WriteLine("Employee not found.");
            return null;
        }

        private static decimal ReadDecimal()
        {
            while (true)
            {
                string? input = Console.ReadLine();
                if (decimal.TryParse(input, out decimal value))
                {
                    return value;
                }
                Console.Write("Enter a valid decimal number: ");
            }
        }

        private static double ReadDouble()
        {
            while (true)
            {
                string? input = Console.ReadLine();
                if (double.TryParse(input, out double value))
                {
                    return value;
                }
                Console.Write("Enter a valid number: ");
            }
        }
    }
}
