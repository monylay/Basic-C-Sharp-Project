using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create an instance of number struct
            Number number = new Number();

            //assign a decimal value to the amount property
            number.Amount = 25.50m;

            Console.WriteLine("Amount: " + number.Amount);
        }
    }
}
