
using System;
using System.Runtime.CompilerServices;
using Software_house_project;
using Software_house_project.SERVICE;
using Software_house_project.services;

namespace Software_house_project.UI
{
    public class AdminUI
    {
        private readonly AdminService _service;

        public AdminUI()
        {
            _service = new AdminService();
        }

        public void ShowMenu()
        {
            while (true)
            {

                Console.WriteLine("\n===== SOFTWARE HOUSE MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. View all employees");
                Console.WriteLine("2. Add employee");
                Console.WriteLine("3. Search by employee ID");
                Console.WriteLine("4. Delete employee");
                Console.WriteLine("5. Change employee salary");
                Console.WriteLine("6. Sort employees by name");
                Console.WriteLine("7. Search by choices");
                Console.WriteLine("8. Paginated view");
                Console.WriteLine("9. Exit");

                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                    ViewEmployeesUI();
                else if (choice == "2")
                    AddEmployeeUI();
                else if (choice == "3")
                    SearchEmployeeUI();
                else if (choice == "4")
                    DeleteEmployeeUI();
                else if (choice == "5")
                    ChangeSalaryUI();
                else if (choice == "6")
                    SortEmployeesUI();
                else if (choice == "7")
                    SearchEmployeebychoicesUI();
                else if (choice == "8")
                    PaginatedViewUI();
                else if (choice == "9")
                {
                    Console.WriteLine("Exiting ");
                    return;
                }
                else
                    Console.WriteLine("Invalid choice!");
            }
        }

        private void ViewEmployeesUI()
        {
            var employees = _service.GetAllEmployees();

            Console.WriteLine("\n----- ALL EMPLOYEES -----");

            foreach (employee emp in employees)
            {
                Console.WriteLine(
                    "ID: " + emp.id +
                    "   Name: " + emp.name +
                    "   Age: " + emp.age +
                    "   Salary: " + emp.salary +
                    "   Address: " + emp.address);
            }
        }

        private void AddEmployeeUI()
        {
            Console.Write("Enter employee name: ");
            string name = Console.ReadLine();

            Console.Write("Enter employee ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter employee salary: ");
            float salary = float.Parse(Console.ReadLine());

            Console.Write("Enter employee age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Enter employee address: ");
            string address = Console.ReadLine();

            employee emp = new employee(
                name, id, salary, age, address);

            _service.AddEmployee(emp);

            Console.WriteLine("Employee added successfully!");
        }

        private void SearchEmployeeUI()
        {
            Console.Write("Enter employee ID to search: ");
            int id = int.Parse(Console.ReadLine());

            employee emp = _service.SearchEmployee(id);

            if (emp != null)
            {
                Console.WriteLine("\nEmployee found!");
                Console.WriteLine("Name: " + emp.name);
                Console.WriteLine("ID: " + emp.id);
                Console.WriteLine("Salary: " + emp.salary);
                Console.WriteLine("Age: " + emp.age);
                Console.WriteLine("Address: " + emp.address);
            }
            else
            {
                Console.WriteLine("Employee not found!");
            }
        }

        private void DeleteEmployeeUI()
        {
            Console.Write("Enter employee ID to delete: ");
            int id = int.Parse(Console.ReadLine());

            if (_service.DeleteEmployee(id))
                Console.WriteLine("Employee deleted successfully!");
            else
                Console.WriteLine("Employee not found!");
        }

        private void ChangeSalaryUI()
        {
            Console.Write("Enter employee ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter new salary: ");
            int salary = int.Parse(Console.ReadLine());

            if (_service.ChangeSalary(id, salary))
                Console.WriteLine("Salary updated successfully!");
            else
                Console.WriteLine("Employee not found!");
        }

        private void SortEmployeesUI()
        {
            var employees = _service.SortByName();

            Console.WriteLine("\n----- EMPLOYEES SORTED BY NAME -----");

            foreach (employee emp in employees)
            {
                Console.WriteLine(
                    emp.name + "  ID: " + emp.id +
                    "   Salary: " + emp.salary);
            }
        }
        //Question no _01
        private void SearchEmployeebychoicesUI()
        {
            Console.WriteLine("1. Search by Name");
            Console.WriteLine("2. Search by ID");
            Console.WriteLine("3. Search by Age Category");
            Console.WriteLine("4. Search by Range of Salary ");

            Console.Write("Enter choice: ");
            int choice = int.Parse(Console.ReadLine());

            string name = "";
            int id = 0;
            int category = 0;
            float min = 0, max = 0;

            if (choice == 1)
            {
                Console.Write("Enter name: ");
                name = Console.ReadLine();
            }
            else if (choice == 2)
            {
                Console.Write("Enter ID: ");
                id = int.Parse(Console.ReadLine());
            }
            else if (choice == 3)
            {
                Console.WriteLine("1. Junior ");
                Console.WriteLine("2. middle aged ");
                Console.WriteLine("3. Senior ");

                category = int.Parse(Console.ReadLine());
            }
            else if (choice == 4)
            {
                Console.Write("Enter minimum salary: ");
                min = float.Parse(Console.ReadLine());

                Console.Write("Enter maximum salary: ");
                max = float.Parse(Console.ReadLine());
            }

            var result = _service.SearchEmployee(choice, name, id, category, min, max);

            if (result.Count == 0)
            {
                Console.WriteLine("No employee found!");
            }
            else
            {
                foreach (employee e in result)
                {
                    Console.WriteLine(e.name + " , " + e.id + " , " + e.age + " , " + e.salary);
                }
            }
        }
        private void PaginatedViewUI()
        {
            Console.WriteLine("Enter the page size(record you want to display in one page):");
            int size = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the navigation:");
            string navigation = Console.ReadLine();

            if (navigation == "F")
            {
                Console.WriteLine(" The First page of the View");
            }
            else if (navigation == "N")
            {
                Console.WriteLine("The next Page of the View ");
            }
            else if (navigation == "P")
            {
                Console.WriteLine("prevoius page");
            }
            else if (navigation == "L")
            {
                Console.WriteLine("Last page");
            }
            else
            {
                Console.WriteLine("you exitted!!!");
            }
        }
    }
}
   

