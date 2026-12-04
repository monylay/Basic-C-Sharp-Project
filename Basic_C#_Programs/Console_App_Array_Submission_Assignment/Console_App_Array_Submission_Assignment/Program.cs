using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Console_App_Array_Submission_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] words = new string[5]; // Create an array of strings with a length of 5
            words[0] = "Hello";
            words[1] = "My";
            words[2] = "Name";
            words[3] = "Is";
            words[4] = "Pomi";
            int chose;

            do
            {
                Console.WriteLine("Please select an index number between 0 and 4 to display a word from the array:"); // Prompt the user to select an index number
                chose = Convert.ToInt32(Console.ReadLine());

                if (chose < 0 || chose >= words.Length) // Check if the selected index is within the valid range of the array
                {
                    Console.WriteLine("Invalid index number. Please try again."); // Display an error message if the index is out of range
                }

            } while (chose < 0 || chose >= words.Length); // Repeat the prompt until a valid index is selected

            Console.WriteLine(words[chose]); // Display the word at the selected index



            int[] numbers = new int[4]; // Create an array of integers with a length of 4
            numbers[0] = 5;
            numbers[1] = 10;
            numbers[2] = 15;
            numbers[3] = 20;

            int numberChoice;

            do
            {
                Console.WriteLine("Please select an index number between 0 and 3 to display a number from the array:"); // Prompt the user to select an index number
                numberChoice = Convert.ToInt32(Console.ReadLine());
                if (numberChoice < 0 || numberChoice >= numbers.Length) // Check if the selected index is within the valid range of the array
                {
                    Console.WriteLine("Invalid index number. Please try again."); // Display an error message if the index is out of range
                }
            } while (numberChoice < 0 || numberChoice >= numbers.Length); // Repeat the prompt until a valid index is selected
           
            Console.WriteLine(numbers[numberChoice]); // Display the number at the selected index


            List<string> colors = new List<string>(); // Create a list of strings to store colors
            colors.Add("Red");
            colors.Add("Blue");
            colors.Add("Green");
            colors.Add("Purple");

            //Display the list of colors to the user
            Console.WriteLine("Available colors:");

            for (int i = 0; i < colors.Count; i++)
            {
                Console.WriteLine(i + ": " + colors[i]); // Display the index and color name
            }

            int colorChoice;

            do
            {
                Console.WriteLine("Please select a color by its index number: "); // Prompt the user to select a color by its index number
                colorChoice = Convert.ToInt32(Console.ReadLine());

                if (colorChoice < 0 || colorChoice >= colors.Count) // Check if the selected index is within the valid range of the list
                {
                    Console.WriteLine("Invalid selection. Please try again."); // Display an error message if the index is out of range
                }
            } while (colorChoice < 0 || colorChoice >= colors.Count); // Repeat the prompt until a valid index is selected

            //Display the selected color to the user
            Console.WriteLine("You selected: " + colors[colorChoice]); // Display the selected color

        }
    }
}
