// See https://aka.ms/new-console-template for more information

using System.Threading;
using System;
using System.Globalization;
internal class Program
{
    private static void Main()
    {
        while (true)
        {
            Console.WriteLine("insert any standard addition or subtraction equation in the form of num1 + - / * num2 ");
            Console.WriteLine("input equation:");
            var equation = Console.ReadLine();
            var ES = equation.Split(' ');
            var num1 = ES[0];
            var op = ES[1];
            var num2 = ES[2];
            int.Parse(num1);
            int num1c = Convert.ToInt32(num1);
            int.Parse(num2);
            int num2c = Convert.ToInt32(num2);
            string equationF = ("" + num1 + " " + op + " " + num2);
            Thread.Sleep(200);
            Console.WriteLine("------------------------------------------------------------------------------------------");
            Console.WriteLine("     ");
            Thread.Sleep(200);
            Console.WriteLine("Done");
            Console.ForegroundColor = ConsoleColor.White;
            if (op == "+")
            {
                int sum = num1c + num2c;
                Console.WriteLine("" + equationF + " = " + sum);
            }
            else if (op == "-")
            {
                int sum = num1c - num2c;
                Console.WriteLine("" + equationF + " = " + sum);
            }
            else if (op == "/")
            {
                int sum = num1c / num2c;
                Console.WriteLine("" + equationF + " = " + sum);
            }
            else if (op == "*")
            {
                int sum = num1c * num2c;
                Console.WriteLine("" + equationF + " = " + sum);
            }
            Console.ResetColor();
            Console.WriteLine("     ");
            Thread.Sleep(200);
            Console.WriteLine("------------------------------------------------------------------------------------------");
            Thread.Sleep(200);
            Console.WriteLine("     ");                            
        }                            	
    }
}

            