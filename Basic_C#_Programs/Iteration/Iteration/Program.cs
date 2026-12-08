using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iteration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] testScores = { 98, 99, 85, 70, 82, 34, 91, 90, 94 }; //array of test scores

            //for (int i = 0; i < testScores.Length; i++) //loop through the array
            //{
            //    if (testScores[i] > 85) //if the test score is greater than 85
            //    {
            //        Console.WriteLine("Passing test score: " + testScores[i]); //print the passing test score
            //    }
            //}
            //Console.ReadLine();


            //string[] names = { "Pomi", "Goldie", "Pearl", "Luna" }; //array of names

            //for (int p = 0; p < names.Length; p++)
            //{
            //    {
            //        Console.WriteLine(names[p]);
            //    }
            //}
            //Console.ReadLine();


            //List<int> testScores = new List<int>(); //list of test scores
            //testScores.Add(98);
            //testScores.Add(99);
            //testScores.Add(85);
            //testScores.Add(70);
            //testScores.Add(82);
            //testScores.Add(34);
            //testScores.Add(91);
            //testScores.Add(90);
            //testScores.Add(94);

            //foreach (int score in testScores) //loop through the list
            //{
            //    if (score > 85) //if the test score is greater than 85
            //    {
            //        Console.WriteLine("Passing test score: " + score); //print the passing test score
            //    }
            //}
            //Console.ReadLine();


            //List<string> names = new List<string>() { "Pomi", "Goldie", "Pearl", "Luna" }; //list of names
            //foreach (string name in names) //loop through the list
            //{
            //    //if (name == "Pomi") //if the name is Pomi
            //    //{
            //    //    Console.WriteLine(name); //print the name
            //    //}
            //    Console.WriteLine(name); //print the name
            //}
            //Console.ReadLine();


            List<int> testScores = new List<int>() { 98, 99, 85, 70, 82, 34, 91, 90, 94 }; //list of test scores
            List<int> passingScores = new List<int>(); //list of passing test scores
            foreach (int score in testScores)
            {
                if (score > 85) //if the test score is greater than 85
                {
                    passingScores.Add(score); //add the passing test score to the list
                }
            }

            Console.WriteLine(passingScores.Count); //print the number of passing test scores)
            Console.ReadLine();
        }
    }
}
