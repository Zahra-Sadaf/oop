using Software_house_project.SERVICE;
using System;
using System.Collections.Generic;
using System.Text;

namespace Software_house_project.UI_LAYER
{
    internal class EmployeeUI
    {
        private readonly EmployeeService _service;

        public EmployeeUI()
        {
            _service = new EmployeeService();
        }

        public void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("\n========== EMPLOYEE MENU ==========");
                Console.WriteLine("1. View my profile");
                Console.WriteLine("2. Update my profile");
                Console.WriteLine("3. View my salary");
                Console.WriteLine("4. Check my increment");
                Console.WriteLine("5. Exit");

                Console.Write("\nEnter your choice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    ViewProfileUI();
                }
                else if (choice == "2")
                {
                    UpdateProfileUI();
                }
                else if (choice == "3")
                {
                    ViewSalaryUI();
                }
                else if (choice == "4")
                {
                    CheckIncrementUI();
                }
                else if (choice == "5")
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid choice! ");
                }
            }
        }

        private void ViewProfileUI()
        {
            Console.Write("Enter your employee ID: ");
            int id = int.Parse(Console.ReadLine());

            employee emp = _service.SearchEmployee(id);

            if (emp != null)
            {
                Console.WriteLine("\n----- MY PROFILE -----");
                Console.WriteLine("Name: " + emp.name);
                Console.WriteLine("ID: " + emp.id);
                Console.WriteLine("Age: " + emp.age);
                Console.WriteLine("Salary: " + emp.salary);
                Console.WriteLine("Address: " + emp.address);
            }
            else
            {
                Console.WriteLine("Employee ID not found!");
            }
        }

        private void UpdateProfileUI()
        {
            Console.Write("Enter your employee ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter new age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Enter new address: ");
            string address = Console.ReadLine();

            if (_service.UpdateProfile(id, age, address))
            {
                Console.WriteLine("Profile updated successfully!");
            }
            else
            {
                Console.WriteLine("Employee ID not found!");
            }
        }

        private void ViewSalaryUI()
        {
            Console.Write("Enter your employee ID: ");
            int id = int.Parse(Console.ReadLine());

            float salary = _service.GetSalary(id);

            if (salary != -1)
            {
                Console.WriteLine("Your salary: " + salary);
            }
            else
            {
                Console.WriteLine("Employee ID not found!");
            }
        }

        private void CheckIncrementUI()
        {
            Console.Write("Enter your employee ID: ");
            int id = int.Parse(Console.ReadLine());

            float increment = _service.GetIncrement(id);

            if (increment != -1)
            {
                Console.WriteLine("Your 10% increment amount: " + increment);
            }
            else
            {
                Console.WriteLine("Employee ID not found!");
            }
        }
    }
}
