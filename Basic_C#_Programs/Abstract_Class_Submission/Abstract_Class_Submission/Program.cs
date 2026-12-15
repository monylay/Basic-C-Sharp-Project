using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Class_Submission
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //instantiate an employee object
            Employee employee = new Employee();

            //assign values to the inherited properties
            employee.FirstName = "Sample";
            employee.LastName = "Student";

            //call the implemented SayName method
            employee.SayName();

            Console.ReadLine();
        }
    }
}
