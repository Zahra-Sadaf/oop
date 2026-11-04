
using System;
using System.Collections.Generic;
using Software_house_project;

namespace Software_house_project.services
{
    public class AdminService
    {
        private readonly adminrepository _repository;
        private List<employee> employees;

        public AdminService()
        {
            _repository = new adminrepository();

            employees = _repository.GetAll();

            if (employees.Count == 0)
            {
                employees.Add(new employee("Ali", 101, 50000, 25, "Lahore"));
                employees.Add(new employee("Zara", 102, 45000, 24, "Lahore"));
                employees.Add(new employee("Faiza", 103, 55000, 26, "Karachi"));
                employees.Add(new employee("Nisa", 104, 40000, 23, "Lahore"));
                employees.Add(new employee("Shayaan", 105, 60000, 27, "Islamabad"));
                employees.Add(new employee("Ayaan", 106, 52000, 25, "Lahore"));
                employees.Add(new employee("Abdullah", 107, 65000, 28, "Karachi"));
                employees.Add(new employee("Manal", 108, 42000, 24, "Lahore"));
                employees.Add(new employee("Faria", 109, 58000, 26, "Islamabad"));
                employees.Add(new employee("Gul", 110, 38000, 22, "Karachi"));

                _repository.SaveAll(employees);
            }
        }

        public List<employee> GetAllEmployees()
        {
            return employees;
        }

        public void AddEmployee(employee emp)
        {
            employees.Add(emp);
            _repository.SaveAll(employees);
        }

        public employee SearchEmployee(int id)
        {
            foreach (employee emp in employees)
            {
                if (emp.id == id)
                {
                    return emp;
                }
            }

            return null;
        }

        public bool DeleteEmployee(int id)
        {
            employee emp = SearchEmployee(id);

            if (emp == null)
                return false;

            employees.Remove(emp);
            _repository.SaveAll(employees);

            return true;
        }

        public bool ChangeSalary(int id, float newSalary)
        {
            employee emp = SearchEmployee(id);

            if (emp == null)
                return false;

            emp.salary = newSalary;
            _repository.SaveAll(employees);

            return true;
        }

        public List<employee> SortByName()
        {
            for (int i = 0; i < employees.Count - 1; i++)
            {
                for (int j = 0; j < employees.Count - i - 1; j++)
                {
                    if (employees[j].name.CompareTo(employees[j + 1].name) > 0)
                    {
                        employee temp = employees[j];
                        employees[j] = employees[j + 1];
                        employees[j + 1] = temp;
                    }
                }
            }

            _repository.SaveAll(employees);

            return employees;
        }
       
        public List<employee> SearchEmployee(int choice, string name, int id, int category, float min, float max)
        {
            List<employee> result = new List<employee>();

            foreach (employee emp in employees)
            {
                if (choice == 1)
                {
                    // Search by name
                    for (int i = 0; i < emp.name.Length; i++)
                    {
                        char ch = emp.name[i];

                        if (ch >= 'A' && ch <= 'Z')
                            ch = (char)(ch + 32);

                        char search = name[0];

                        if (search >= 'A' && search <= 'Z')
                            search = (char)(search + 32);

                        if (ch == search)
                        {
                            result.Add(emp);
                            break;
                        }
                    }
                }
                else if (choice == 2)
                {
                    // Search by ID
                    if (emp.id == id)
                        result.Add(emp);
                }
                else if (choice == 3)
                {
                    // Search by age category
                    if (category == 1 && emp.age < 25)
                        result.Add(emp);

                    else if (category == 2 && emp.age >= 25 && emp.age <= 30)
                        result.Add(emp);

                    else if (category == 3 && emp.age > 30)
                        result.Add(emp);
                }
                else if (choice == 4)
                {
                    // Search by salary range
                    if (emp.salary >= min && emp.salary <= max)
                        result.Add(emp);
                }
            }

            return result;
        }
     
    }
   
}