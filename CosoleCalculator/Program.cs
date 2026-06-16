using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace CosoleCalculator
{
    internal class Program
    {
        static void Main(string[] args)
            // Console Calculator

            
           
        {
            
            double num1 = 0;
            double num2 = 0;
            double result = 0;

            Console.WriteLine("------------------");
            Console.WriteLine("Console Calculator");
            Console.WriteLine("------------------");

            Console.WriteLine("Enter number 1: ");
            num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter number 2: ");
            num2 = Convert.ToDouble(Console.ReadLine());


            Console.WriteLine("Choose an operation");
            Console.WriteLine("\t+ : Add ");
            Console.WriteLine("\t - : ");
            Console.WriteLine("\t * : Multply");
            Console.WriteLine("\t/: Divide");
            Console.WriteLine("Enter an operation");
            

            switch(Console.ReadLine())



            {

            case "+":
                    
                    result = num1 + num2;
                    Console.WriteLine($"Your result: {num1} + {num2} = " + result);
                    break;



                case "-":

                    result = num1 - num2;
                    Console.WriteLine($"Your result: {num1} - {num2} = " + result);
                    break;

                case "*":

                    result = num1 * num2;
                    Console.WriteLine($"Your result: {num1} * {num2} = " + result);
                    break;


                case "/":

                    result = num1 / num2;
                    Console.WriteLine($"Your result: {num1} / {num2} = " + result);
                    break;

                default:
                    Console.WriteLine("That was not a valid option");
                 break;
            }


            
               
            

        }

    }
}
