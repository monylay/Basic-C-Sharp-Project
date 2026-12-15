using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Class_Submission
{
    public abstract class Person
    {
        //property that stores the person first name
        public string FirstName { get; set; }

        //store last name
        public string LastName { get; set; }

        //abstract method that must be implemented by a non abstract class that inherits from Person
        public abstract void SayName();
    }
}
