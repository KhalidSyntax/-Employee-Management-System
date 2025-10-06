using System;
using System.Collections.Generic;

namespace EmployeeManagementSystem
{
    interface IPayable
    {
        void PaySalary();
    }

    public abstract class Employee : IPayable
    {
        public string Name { get; set; }
        public double Salary { get; set; }

        public Employee(string name, double salary)
        {
            Name = name;
            Salary = salary;
        }

        public abstract void PaySalary();

        public virtual void CalculateBonus()
        {
            Console.WriteLine($"{Name} has a bonus of 1000");
        }
    }

    public class Manager : Employee
    {
        public Manager(string name, double salary) : base(name, salary) { }

        public override void CalculateBonus()
        {
            Console.WriteLine($"{Name} (Manager) has a bonus of 5000");
        }

        public override void PaySalary()
        {
            Console.WriteLine($"Paying salary {Salary} to Manager {Name}");
        }
    }

    public class Developer : Employee
    {
        public Developer(string name, double salary) : base(name, salary) { }

        public override void CalculateBonus()
        {
            Console.WriteLine($"{Name} (Developer) has a bonus of 3000");
        }

        public override void PaySalary()
        {
            Console.WriteLine($"Paying salary {Salary} to Developer {Name}");
        }
    }

    internal class Program
    {
        static void AddEmployee(List<Employee> employees, List<IPayable> payables)
        {
            Console.WriteLine("Enter your name: ");
            string name = Console.ReadLine();
            while(string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty. Enter again: ");
                name = Console.ReadLine();
            }

            double salary;
            Console.WriteLine("Enter salary: ");
            while (!double.TryParse(Console.ReadLine(), out salary) || salary <= 0)
            {
                Console.Write("Invalid input! Please enter a valid positive salary: ");
            }

            string type;
            do
            {
                Console.Write("Enter type (1-Manager, 2-Developer): ");
                type = Console.ReadLine();

                if (type == "1")
                {
                    var manager = new Manager(name, salary);
                    employees.Add(manager);
                    payables.Add(manager);
                }
                else if (type == "2")
                {
                    var developer = new Developer(name, salary);
                    employees.Add(developer);
                    payables.Add(developer);
                }
                else
                {
                    Console.WriteLine("Invalid type!");
                    type = "";
                }
            } while (string.IsNullOrWhiteSpace(type));

            
            Console.WriteLine("Employee added successfully!");
        }

        static void CalculateBonuses(List<Employee>employees)
        {
            Console.WriteLine("\n=== Calculate Bonuses ===");
            if(employees.Count == 0)
            {
                Console.WriteLine("No employees found!");
                return;
            }

            foreach (var emp in employees)
            {
                emp.CalculateBonus();
            }
        }

        static void PaySalaries(List<IPayable>payables)
        {
            Console.WriteLine("\n=== Paying Salaries ===");
            if(payables.Count==0)
            {
                Console.WriteLine("No employees to pay!");
                return;
            }

            foreach(var pay in payables)
            {
                pay.PaySalary();
            }
        }

        static void DisplayEmployees(List<Employee>employees)
        {
            Console.WriteLine($"\n=== Employee List ({employees.Count}) ===");
            if (employees.Count == 0)
            {
                Console.WriteLine("No employees available!");
                return;
            }
            foreach (var emp in employees)
            {
                Console.WriteLine($"Name: {emp.Name} - Salary: {emp.Salary:C} - Type: {emp.GetType().Name}");
            }
        }

        static void PauseAndClear()
        {
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
            Console.Clear();
        }

        static void Start()
        {
            List<Employee> employees = new List<Employee>();
            List<IPayable> payables = new List<IPayable>();

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== Employee Managment Menu ===");
                Console.WriteLine("1- Add Employee");
                Console.WriteLine("2- Calculate Bonuses");
                Console.WriteLine("3- Pay Salaries");
                Console.WriteLine("4- Display Employees");
                Console.WriteLine("5- Exit");
                Console.WriteLine("\nChoose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddEmployee(employees, payables);
                        PauseAndClear();
                        break;

                    case "2":
                        CalculateBonuses(employees);
                        PauseAndClear();
                        break;

                    case "3":
                        PaySalaries(payables);
                        PauseAndClear();
                        break;

                    case "4":
                        DisplayEmployees(employees);
                        PauseAndClear();
                        break;

                    case "5":
                        exit = true;
                        Console.WriteLine("\nExiting Program...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice Try again.");
                        PauseAndClear();
                        break;
                }
            }
        }

        static void Main(string[] args)
        {
            Start();
            Console.ReadKey();
        }
    }
}
