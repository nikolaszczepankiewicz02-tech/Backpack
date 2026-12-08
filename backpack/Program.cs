using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Numerics;

namespace backpack
{
    class Program
    {

        static void Main(string[] args)
        {
            bool minBool = true;
            int number = 0;
            int sum = 0;

            while (minBool)
            {
                Console.WriteLine("Welcome to menu!");
                Console.WriteLine("[1] - Save a Number");
                Console.WriteLine("[2] - add second number");
                Console.WriteLine("[3] - add third number");
                Console.WriteLine("[4] - End program");

                int input = Convert.ToInt32(Console.ReadLine());


                switch (input)
                {
                    case 1: 
                           Console.WriteLine("Write your number:");
                           number = Convert.ToInt32(Console.ReadLine());
                           break;
                    case 2:
                        Console.WriteLine("write second number: ");
                        int num2 = Convert.ToInt32(Console.ReadLine());
                        sum = number + num2;
                        Console.WriteLine("your new number is: " + sum);
                   

                        break;
                    case 3:
                        Console.WriteLine("write third number: ");
                        int num3 = Convert.ToInt32(Console.ReadLine());
                        sum += num3;
                        Console.WriteLine("your new number is: " + sum);
                        break;

                    case 4:
                        minBool = false;
                        break;
                    default:
                        Console.WriteLine("you most pick menu between 1-3");
                        break;
                }

            }    
        }
    }
}