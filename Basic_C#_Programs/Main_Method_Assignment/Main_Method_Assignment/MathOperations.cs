using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main_Method_Assignment
{
    public class MathOperations
    {
        public int Calculate(int number) //method takes an interger and adds 10
        {
            int result = number + 10;
            return result;
        }

        public int Calculate(decimal number) //method that takes decimal and mutiplies by 2
        {
            decimal result = number * 2;
            return Convert.ToInt32(result);
        }

        public int Calculate(string number)
        {
            try
            {
                int convertedNumber = Convert.ToInt32(number); //convert string into integer

                int result = convertedNumber - 5; //perform math

                return result; //return result as an interger
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message); //display error message if conversion fails
                return 0;
            }
        }
        
    }
}
