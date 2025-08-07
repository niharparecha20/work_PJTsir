using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace work_PJTsir
{
    class Student
    {
        private string firstname;
        private string lastname;

        public string getFirstName()
        {
            return firstname;
        }

        public void setFirstname(string fstname)
        {
            this.firstname = fstname;
        }
        //2nd win

        public string FirstName
        {
            get { return firstname; }
            set { lastname = value; }

        }
    }
    class Test
    {
        static void Main()
        {
            Student obj = new Student();
            //1st
            obj.setFirstname("Ramesh");
            Console.WriteLine(obj.getFirstName());
            //2nd win

            obj.FirstName = "Ramesh";
            Console.WriteLine(obj.getFirstName());
        }
    }
}