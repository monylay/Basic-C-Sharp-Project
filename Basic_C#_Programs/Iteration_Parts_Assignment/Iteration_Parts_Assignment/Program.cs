using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iteration_Parts_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////Console App Part One Assignment
            ////1. one-dimensional array of strings

            //string[] colors = { "Red", "Blue", "Green", "Yellow", "Purple" };

            ////2. ask the user to input some text
            //Console.WriteLine("Please enter some text:");
            //string userInput = Console.ReadLine();

            ////3. create a loop that iterates through each string in the array and adds the user’s text input to the end of each string
            //for (int i = 0; i < colors.Length; i++)
            //{
            //    colors[i] += " " + userInput; // Concatenate user input to each color

            //}

            ////4. create a second loop that prints off each string in the array one at a time
            //foreach (string color in colors) // Use foreach loop to print each color
            //{
            //    Console.WriteLine(color); // Print each color with user input
            //}

            //Part Two Assignment
            //while (true) // Infinite loop to continuously ask for user input
            //{
            //    Console.WriteLine("Enter some text or type 'exit' to stop: "); // Prompt the user for input
            //    string userInput = Console.ReadLine(); // Read user input

            //    if (userInput == "exit") // Check if user wants to exit
            //    {
            //        break; // Exit the loop if user types 'exit'
            //    }
            //    Console.WriteLine(userInput); // Print the user input
            //}

            //Part Three Assignment
            //1. loop where the comparsion thats used to determine whether to continue iterating the loop is a "," operator

            //int count = 0; // Initialize count variable

            //while (count < 5) // Loop will continue as long as count is less than 5
            //{
            //    Console.WriteLine("Count is: " + count); // Print the current count
            //    count++; // Increment count by 1
            //}

            ////3. add loop where comparison thats used to determine whether to continue iterating the loop is a "<=" operator
            //for (int i = 0; i <=5; i++) // Loop will continue as long as i is less than or equal to 5
            //{
            //    Console.WriteLine(i); // Print the current value of i
            //}

            //Part Four Assignment
            //1. list of strings where each item in the list is unique
            //List<string> fruits = new List<string>();
            //fruits.Add("Apple");
            //fruits.Add("Banana");
            //fruits.Add("Cherry");
            //fruits.Add("Mango");
            //fruits.Add("Orange");

            //bool found = false; // Variable to track if a match is found

            //while (!found)
            //{
            //    //2. ask the user to input text to search for in the list
            //    Console.WriteLine("Please enter a fruit to search for: ");
            //    string searchInput = Console.ReadLine();

            //    //3. loop that iterates through list and then display the index of list item that contains matching text on screen
            //    for (int i = 0; i < fruits.Count(); i++) // Loop through each item in the list
            //    {
            //        if (string.Equals(fruits[i], searchInput, StringComparison.OrdinalIgnoreCase)) // Check if the current item matches the user input
            //        {
            //            Console.WriteLine("Matching item found at index: " + i); // Print the index of the matching item
            //            found = true; // Set found to true since a match was found
            //            break; // Stop the loop from executing once a match has been found
            //        }
            //    }

            //    //4. add code to check if user put in text that isnt on the list and if they did, tell user their input is not on the list
            //    if (!found) // If no match was found after the loop
            //    {
            //        Console.WriteLine("Your input is not on the list."); // Inform the user that their input was not found
            //    }

            //}
            ////5. add code that stops the loop from excuting once a match has been found
            // //break;

            //Part Five Assignment
            //1. List of strings that has at least two identical strings in the list
            //List<string> fruits = new List<string>();
            //fruits.Add("Apple");
            //fruits.Add("Banana");
            //fruits.Add("Orange");
            //fruits.Add("Apple"); // Duplicate item
            //fruits.Add("Grape");

            //bool found = false; // Variable to track if a match is found

            //Console.WriteLine("Please enter a fruit to search for: "); // Prompt the user for input
            //string searchInput = Console.ReadLine(); // Read user input

            ////2. create a loop that iterates through the list and then displays the indices of the list items that contain matching text on the screen
            //for (int i = 0; i < fruits.Count(); i++) // Loop through each item in the list
            //{
            //    if (fruits[i].Equals(searchInput, StringComparison.OrdinalIgnoreCase)) // Check if the current item matches the user input
            //    {
            //        Console.WriteLine("Matching item found at index: " + i); // Print the index of the matching item
            //        found = true; // Set found to true since a match was found
            //    }
            //}

            ////3. add code to loop to check if the user put in text that isnt on the list and if they did, tell the user their input is not on the list
            //if (!found) // If no match was found after the loop
            //{
            //    Console.WriteLine("Your input is not on the list."); // Inform the user that their input was not found
            //}

            //Part Six Assignment
            //1. list of strings that has at least two identical strings in the list
            List<string> fruits = new List<string>();
            fruits.Add("Apple");
            fruits.Add("Banana");
            fruits.Add("Orange");
            fruits.Add("Apple"); // Duplicate item
            fruits.Add("Grape");

            //2. create a foreach loop that evaluates each item in the list and displays a message showing the string and whether or not it has already appeared in the list
            List<string> seenFruits = new List<string>(); // List to keep track of seen fruits

            foreach (string fruit in fruits) // Loop through each fruit in the list
            {
                if (seenFruits.Contains(fruit)) // Check if the fruit has already been seen
                {
                    Console.WriteLine(fruit + " - this item is a duplicate");
                }
                else
                {
                    Console.WriteLine(fruit + " - this item is unique");
                    seenFruits.Add(fruit); // Add the fruit to the seen list
                }
            }

        }
    }
}
