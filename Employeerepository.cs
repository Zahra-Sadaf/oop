using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Software_house_project.REPOSITORY
{
    internal class Employeerepository
    {
        private readonly string _filepath = "employees.txt";

        public List<employee> GetAll()
        {
            List<employee> employees = new List<employee>();

            if (!File.Exists(_filepath))
            {
                return employees;
            }

            string[] lines = File.ReadAllLines(_filepath);

            foreach (string line in lines)
            {
                string[] data = line.Split(',');

                employee emp = new employee(
                    data[0],
                    int.Parse(data[1]),
                    float.Parse(data[2]),
                    int.Parse(data[3]),
                    data[4]
                );

                employees.Add(emp);
            }

            return employees;
        }

        public void SaveAll(List<employee> employees)
        {
            StreamWriter writer = new StreamWriter(_filepath, false);

            foreach (employee emp in employees)
            {
                writer.WriteLine(emp.ToString());
            }

            writer.Close();
        }
    }
}

