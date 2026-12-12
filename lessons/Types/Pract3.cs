using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Pract3
    {
        public void Run()
        {
            //Task1();
            Task2();
        }

        private void Task2()
        {
            Console.WriteLine("Select Figure: ");
            var values = Enum.GetValues(typeof(Figures.Forms));
            foreach (var i in values)
            {
                Console.Write((int) i);
                Console.Write(": ");
                Console.WriteLine(i.ToString());
                int n = Convert.ToInt32(Console.ReadLine()!);
                switch ((Figures.Forms)n)
                {
                    case Figures.Forms.Rectangle:
                        //new Figures.Rectangle().Print(5,4);
                        break;
                    case Figures.Forms.Triangle:
                        break;
                    case Figures.Forms.Square:
                        break;
                }

            }
        }

        private void Task1()
        {
            Console.WriteLine("How many numbers in series? ");
            int n = Convert.ToInt32(Console.ReadLine()!);
            Console.Write("Odd numbers: ");
            Console.Write(String.Join(' ', Generators.OddNumbers.Generate(n)));
            Console.WriteLine();
            Console.Write("Even numbers: ");
            Console.Write(String.Join(' ', Generators.EvenNumbers.Generate(n)));
            Console.WriteLine();
            // Console.Write("Prime numbers: ");
            // Console.Write(String.Join(' ', Generators.PrimeNumbers.Generate(n)));
            // Console.WriteLine();
            Console.Write("Fibonacci numbers: ");
            Console.Write(String.Join(' ', Generators.FibonacciNumbers.Generate(n)));
            Console.WriteLine();
        }
    }
    
}

namespace C_Sharp_P58.Figures
{
    public enum Forms
    {
        Rectangle,
        Triangle,
        Square
    }

    public class Rectangle
    {
        public static void Print(int rows, int lines)
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < lines; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
    public class Square
    {
        public static void Print(int rows)
        {
            for (int i = 0; i < rows; i++)
            {
                Console.Write("*");
                Console.WriteLine();
            }
        }
    }
}
namespace C_Sharp_P58.Generators
{
    public class OddNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            for (int i = 0; i < count; i++)
            {
                res[i] = 2 * i + 1;
            }

            return res;
        }
    }
    public class EvenNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            for (int i = 0; i < count; i++)
            {
                res[i] = 2 * i;
            }

            return res;
        }
    }
    public class PrimeNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            for (int i = 1; i < count; i++)
            {
                if (i % i == 0 && i % 1 == 0)
                {
                    res[i] = i;
                }
            }

            return res;
        }
    }
    public class FibonacciNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            res[0] = 1;
            res[1] = 1; 
            for (int i = 2; i < count; i++)
            {
                    res[i] = res[i - 1] + res[i - 2];
                
            }

            return res;
        }
    }
}