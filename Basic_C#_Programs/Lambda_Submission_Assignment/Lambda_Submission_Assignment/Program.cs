using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lambda_Submission_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>(); //create a list to store employee objects

            //create employees and add them to list
            employees.Add(new Employee { Id = 1, FirstName = "Joe", LastName = "S" });
            employees.Add(new Employee { Id = 2, FirstName = "Bob", LastName = "B" });
            employees.Add(new Employee { Id = 3, FirstName = "Sarah", LastName = "S" });
            employees.Add(new Employee { Id = 4, FirstName = "Joe", LastName = "W" });
            employees.Add(new Employee { Id = 5, FirstName = "Mike", LastName = "M" });
            employees.Add(new Employee { Id = 6, FirstName = "David", LastName = "D" });
            employees.Add(new Employee { Id = 7, FirstName = "Emily", LastName = "E" });
            employees.Add(new Employee { Id = 8, FirstName = "James", LastName = "J" });
            employees.Add(new Employee { Id = 9, FirstName = "Anna", LastName = "A" });
            employees.Add(new Employee { Id = 10, FirstName = "Kevin", LastName = "K" });

            //create empty list to store employees name Joe
            List<Employee> joeEmployees = new List<Employee>();

            //loop through original list
            foreach (Employee employee in employees)
            {
                //check if employee first name is Joe
                if (employee.FirstName == "Joe")
                {
                    //add matching employee to new list
                    joeEmployees.Add(employee);
                }
            }
            Console.WriteLine("Employees named Joe: ");

            foreach (Employee employee in joeEmployees)
            {
                Console.WriteLine(employee.Id + " - " + employee.FirstName + " " + employee.LastName);
            }

            //create a new list of employee whos first name is Joe lambda expression
            List<Employee> joeLambda = employees.Where(employee => employee.FirstName == "Joe").ToList();

            //display all employees name joe
            Console.WriteLine("Employees named Joe: ");

            foreach (Employee employee in joeLambda)
            {
                Console.WriteLine(employee.Id + " - " + employee.FirstName + " " + employee.LastName);
            }

            //create a new list of employee with ID greater than 5
            List<Employee> IdEmployees = employees.Where(employee => employee.Id > 5).ToList();

            //display employee with ID greater than 5
            Console.WriteLine("Employees with an ID greater than 5: ");

            foreach (Employee employee in IdEmployees)
            {
                Console.WriteLine(employee.Id + " - " + employee.FirstName + " " + employee.LastName);
            }

            Console.ReadLine();
        }
    }
}
