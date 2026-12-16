using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operator_submission
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create first employee object
            Employee employee1 = new Employee();

            //assign info to first employee
            employee1.Id = 1;
            employee1.FirstName = "Pomi";
            employee1.LastName = "Goldie";

            //create second employee object
            Employee employee2 = new Employee();

            //assign info to second employee
            employee2.Id = 1;
            employee2.FirstName = "Pearl";
            employee2.LastName = "Tran";

            //compare both employees using the == operator
            Console.WriteLine(employee1 == employee2);

            //compare both employees using the != operator
            Console.WriteLine(employee1 != employee2);

            Console.ReadLine();
        }
    }
}
