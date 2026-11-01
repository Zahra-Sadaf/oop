using Software_house_project.UI;
using Software_house_project.UI_LAYER;
using System;

namespace Software_house_project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AdminUI admin = new AdminUI();
            EmployeeUI employee = new EmployeeUI();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== SOFTWARE HOUSE MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Admin");
                Console.WriteLine("2. Employee");
                Console.WriteLine("3. Exit");

                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    admin.ShowMenu();
                }
                else if (choice == "2")
                {
                    employee.ShowMenu();
                }
                else if (choice == "3")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice!");
                }
            }
        }
    }
}
