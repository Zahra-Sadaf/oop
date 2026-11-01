using System;
using System.Collections.Generic;
using System.Text;

namespace Software_house_project
{
    public class employee
    {

       
            public string name;
            public int id;
            public float salary;
            public int age;
            public string address;

            public employee() { }
            public employee(string name, int id, float salary, int age, string address)
            {
                this.name = name;
                this.id = id;
                this.salary = salary;
                this.age = age;
                this.address = address;
            }
        
        public override string ToString()
        {
            return $"{name},{id},{salary},{age},{address}";
        }


    }
}
