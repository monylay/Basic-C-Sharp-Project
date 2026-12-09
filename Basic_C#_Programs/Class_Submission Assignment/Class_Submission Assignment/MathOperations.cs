using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Submission_Assignment
{
    public class MathOperations
    {
        public void DivideNumber(int number) //void method that takes an integer and divides it by 2
        {
            int result = number / 2;
            Console.WriteLine(result);
        }

        public void DivideWithOutput(int number, out int result)
        {
            result = number / 2;
        }

        public void DivideNumber(decimal number) //overloaded method that accepts a decimal
        {
            decimal result = number / 2;
            Console.WriteLine(result);
        }

        //public static class StaticMath
        //{
        //    public static void DivideNumber(int number)
        //    {
        //        int result = number / 2;
        //        Console.WriteLine(result);
        //    }
        //}
    }
}
