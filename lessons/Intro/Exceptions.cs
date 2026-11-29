using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Intro
{
    internal class Exceptions
    {
        public void Run()
        {
            Console.WriteLine("Винятки, обробка виняткових ситуацій (Exception Handling)");
            try
            {
                // Потенційно небезпечний код (який може завершитися винятком)
                // вміщують у блок try
                //Factor(0, 0);  //ArgumentOutOfRangeException: Argument must be positive (Parameter 'from')
                //Factor(1, 0);  //ArgumentOutOfRangeException: Argument  must be positive (Parameter 'to')
                Factor(2, 1);  //ArgumentException: Argument 'to' must not be smaller than 'from'
                //Factor(1, 20);   //OverflowException: Integer overflow
                Console.WriteLine(Factor(1,10));
                                
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"ArgumentOutOfRangeException: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"ArgumentException: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"OverflowException: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Undefined Exception: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Finally");
            }
        }

        private int Factor(int from, int to)
        {
            if (from <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(from), "Argument must be positive");
            }
            if (to <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(to), "Argument  must be positive");
            }

            if (from > to)
            {
                throw new ArgumentException($"Argument '{nameof(to)}' must not be smaller than '{nameof(from)}'");
            }
            long res = 1;
            for (int i = from; i <= to; ++i)
            {
                res *= i;
                if (res > int.MaxValue)
                {
                    throw new OverflowException("Integer overflow");
                }
            }
            
            return (int)res;
        }
    }
}

/*
 * Винятки, обробка виняткових ситуацій (Exception Handling)
 * У .NET винятки є частиною платформи і контролюються нею.
 * Винятки позначають, що нормальна робота не може бути продовжена і повідомляють причину виникнення проблеми 
 *  -типом винятку (класом) 
 *  -повідомленням, що передається з об'єктом-винятком 
 * Всі винятки є похідними від спільного класу Exception, але
 * створення винятків цього типу не рекомендується, оскільки
 * губиться інформація про характер винятку. 
 */