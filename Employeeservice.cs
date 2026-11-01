using System;
using System.Collections.Generic;
using System.Text;
using Software_house_project.REPOSITORY;

namespace Software_house_project.SERVICE
{
    internal class EmployeeService
    {
            private readonly Employeerepository _repository;
            private List<employee> employees;

            public EmployeeService()
            {
                _repository = new Employeerepository();
                employees = _repository.GetAll();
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

            public bool UpdateProfile(int id, int newAge, string newAddress)
            {
                employee emp = SearchEmployee(id);

                if (emp == null)
                {
                    return false;
                }

                emp.age = newAge;
                emp.address = newAddress;

                _repository.SaveAll(employees);

                return true;
            }

            
            public float GetSalary(int id)
            {
                employee emp = SearchEmployee(id);

                if (emp == null)
                {
                    return -1;
                }

                return emp.salary;
            }

            public float GetIncrement(int id)
            {
                employee emp = SearchEmployee(id);

                if (emp == null)
                {
                    return -1;
                }

                float increment = emp.salary * 10 / 100;

                return increment;
            }
        }
    }

