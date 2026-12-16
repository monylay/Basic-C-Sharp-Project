using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operator_submission
{
    public class Employee
    {
        //create properties to store employee info
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        //overload the == operator to check if employee ids are equal
        public static bool operator == (Employee emp1, Employee emp2)
        {
            return emp1.Id == emp2.Id;
        }

        //overload the != operator to check if employee ids are different
        public static bool operator != (Employee emp1, Employee emp2)
        {
            return emp1.Id != emp2.Id;
        }
    }
}
