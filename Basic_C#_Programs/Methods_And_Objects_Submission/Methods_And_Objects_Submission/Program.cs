using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methods_And_Objects_Submission
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee(); //instantiate employee object

            //initialize inherited properties
            employee.FirstName = "Sample";
            employee.LastName = "Student";

            //Call the superclass method
            employee.SayName();

            Console.ReadLine();
        }
    }
}
