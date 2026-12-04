using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringFunctions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string name = "Pomi";
            //string quote = "The man said, \"Hello\", Pomi. \n Hello on a new line. \n \t Hello on a tab."; // Escape sequences

            //bool trueOrFalse = name.Contains("m"); // Contains method
            //trueOrFalse = name.EndsWith("s"); // EndsWith method

            //int length = name.Length; // Length property
            //name = name.ToUpper(); // ToUpper method    

            //Console.WriteLine(trueOrFalse);
            //Console.WriteLine(length);
            //Console.WriteLine(name);
            //Console.ReadLine();

            //StringBuilder sb = new StringBuilder(); // StringBuilder class
            //sb.Append("My name is Pomi");
            //Console.WriteLine(sb.ToString());
            //Console.ReadLine();

            //String Assignment
            string name = "Pomi";
            string age = "10";
            name = name.ToUpper();
            Console.WriteLine("Hello, my name is " + name + " and I am " + age + " years old.");
            Console.ReadLine();
        }
    }
}
