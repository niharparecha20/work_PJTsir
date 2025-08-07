using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace work_PJTsir
{
    internal class Employee
    {
        int EmpID;
        string Name;
        string City;

        public Employee()
        {

        }
        public Employee(int EmpID, string Name)
        {
            this.EmpID = EmpID;
            this.Name = Name;
        }
        public Employee(int EmpID, string Name, string City) : this(EmpID, Name)
        { 
            this.City = City;
        }
        public void Display()
        { }
    }
}
