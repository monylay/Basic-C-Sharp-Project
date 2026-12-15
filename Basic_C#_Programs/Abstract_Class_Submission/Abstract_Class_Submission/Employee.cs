using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Class_Submission
{
    //employee inherits from abstract person class
    public class Employee : Person, IQuittable
    {
        //implement abstract SayName method from Person
        public override void SayName()
        {
            //display the employ first and last name
            Console.WriteLine("Name: " + FirstName + " " + LastName);
        }

        //implement the Quit Method from the IQuittable interface
        public void Quit()
        {
            Console.WriteLine(FirstName + " " + LastName + " has quit their job.");
        }
    }
}
