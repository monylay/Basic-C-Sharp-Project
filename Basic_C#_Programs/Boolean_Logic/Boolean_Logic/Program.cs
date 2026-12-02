using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boolean_Logic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(true && false); //outputs false
            Console.WriteLine(true && true); //outputs true
            Console.WriteLine(false && false); //outputs false
            //'AND' operator returns true only if both operands are true


            Console.WriteLine(true || true); //outputs true
            Console.WriteLine(true || false); //outputs true
            Console.WriteLine(false || false); //outputs false)
            //'OR' operator returns true if at least one operand is true

            Console.WriteLine(true == true); //outputs true
            Console.WriteLine(true == false); //outputs false
            Console.WriteLine(false == false); //outputs true
            //'EQUALITY' operator returns true if both operands are the same

            Console.WriteLine(true != true); //outputs false
            Console.WriteLine(true != false); //outputs true
            Console.WriteLine(false != false); //outputs false
            //'INEQUALITY' operator returns true if both operands are different

            Console.WriteLine(true ^ true); //outputs false
            Console.WriteLine(true ^ false); //outputs true
            Console.WriteLine(false ^ false); //outputs false
            //'XOR' operator returns true if both operands are different

            Console.ReadLine();
        }
    }
}
