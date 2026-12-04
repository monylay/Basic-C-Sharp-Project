using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays_and_Lists
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] numArray = new int[5]; // This is an array that can hold 5 integers
            //numArray[0] = 5;
            //numArray[1] = 2;
            //numArray[2] = 10;
            //numArray[3] = 200;
            //numArray[4] = 5000;


            //int[] numArray1 = new int[] { 5, 2, 10, 200, 5000 }; // This is another way to create an array and assign values to it;

            //int[] numArray2 = { 5, 2, 10, 200, 5000, 600, 2300 }; // This is another way to create an array and assign values to it; easiest way

            //numArray2[5] = 650; // This is how you can change a value in an array


            //Console.WriteLine(numArray1[3]);
            //Console.WriteLine(numArray2[3]);
            //Console.ReadLine();


            List<int> intList = new List<int>(); // This is a list that can hold integers
            intList.Add(4); // This is how you can add a value to a list
            intList.Add(10);
            intList.Remove(10); // This is how you can remove a value from a list

            List<string> intList2 = new List<string>(); // This is a list that can hold strings

            intList2.Add("Hello"); // This is how you can add a value to a list
            intList2.Add("Pomi"); // This is how you can add a value to a list
            intList2.Remove("Hello"); // This is how you can remove a value from a list

            Console.WriteLine(intList2[0]); // This is how you can access a value in a list


            //Console.WriteLine(intList[0]); // This is how you can access a value in a list)

            byte[] byteArray = new byte[5]; // This is an array that can hold 5 bytes
        }
    }
}
