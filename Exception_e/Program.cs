using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exception_e
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a number");
            int b = Convert.ToInt32(Console.ReadLine());
            try
            {
                int div = a / b;
                Console.WriteLine("Division result is" + div);
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            /*
             * what is exception?
             * Exception handling is a predefined mechanism to handle run time errors
             * by using try,catch and finally block
             * 
             * purpose of Exception handling?
             * To handle runtime errors we will go for Exception handling whenever an Error is
             * occured while Excepting the program Execetion will not terminate if we have implemented
             * Exception handling mechanism and it will display user fiendly error messages
             * To implement Exeception handling mechanism and it will display user friendly error messages
             * 
             * To implement Exception handling mechanism microsoft is providing a collection of predefined 
             * classes for .net programming Like
             * 1)DividebyZero Exception class
             * 2)Overflow Exception class
             * 3)Formation Exception class
             * 4)Airthematic Exception class and Soon...
             */
        }
    }
}
