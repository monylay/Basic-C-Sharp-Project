using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exception_Handling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //while (true)
            //{
            //    try
            //    {
            //        Console.WriteLine("Pick a number."); //user input
            //        int numberOne = Convert.ToInt32(Console.ReadLine());  //convert string to num
            //        Console.WriteLine("Pick a second number.");
            //        int numberTwo = Convert.ToInt32(Console.ReadLine());
            //        Console.WriteLine("Dividing the two...");
            //        int numberThree = numberOne / numberTwo;
            //        Console.WriteLine(numberOne + " divided by " + numberTwo + " equals " + numberThree);
            //        break; //exit the looop if the division is successful
            //    }
            //    catch (FormatException ex) // catching to make sure user type whole number
            //    {
            //        Console.WriteLine("Please type a whole number.");

            //    }
            //    catch (DivideByZeroException ex) // catch to make sure user does not divide zero
            //    {
            //        Console.WriteLine("Please don't divide by zero");
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine(ex.Message); // general error message
            //    }
            //    finally
            //    {
            //        Console.WriteLine("Calculation attempt completed."); //calc attempt complete
            //    }
            //}
            //Console.ReadLine();


            List<int> numbers = new List<int>() { 10, 20, 30, 40, 50 }; //list of intergers


            try
            {
                Console.WriteLine("Please enter a number to divide by: "); //ask user for number to divide by
                int divisor = Convert.ToInt32(Console.ReadLine());

                foreach (int number in numbers)
                {
                    int result = number / divisor; //divide each integer by user input

                    Console.WriteLine(number + " divided by " + divisor + " equals " + result); //display result
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message); //display error message to user
            }

            Console.WriteLine("Program has exited the try/catch and continue execution.");
            Console.ReadLine();
        }

    }
}