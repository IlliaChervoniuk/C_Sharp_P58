using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class PractDelegat
    {
        delegate void MessagePrinter(String message);

        public void Run()
        {
            Predicate<int>[] tests = [IsOdd, IsEven, IsFibonacci, IsPrime];
            Console.WriteLine("Enter number");
            int number = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Results of checks: ");
            foreach (var test in tests)
            {
                Console.WriteLine($"{test.Method.Name}: {test(number)}");
            }
        }

        private bool IsOdd(int number) => number % 2 == 1;
        private bool IsEven(int number) => number % 2 == 0;
        
        
        private bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (int i = 3; i * i <= number; i ++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
        private bool IsFibonacci(int number)
        {
            if (number < 0) return false;

            int a = 1, b = 1;
            while (a <= number)
            {
                if (a == number) return true;
                int next = a + b;
                a = b;
                b = next;
            }
            return false;
        }


        
        public void Task1()
        {
            MessagePrinter[] printers = [PrintLower, PrintUpper];
            String message = "Hello, World!";
            Console.WriteLine($"Зареєстровано принтерів: {printers.Length}");
            Console.WriteLine("Який використати?");
            int choice = Convert.ToInt32(Console.Read() - '0');
            if (choice <= 1 || choice >= printers.Length)
            {
                throw new ArgumentOutOfRangeException("Wrong number");
            }
            else
            {
                printers[choice - 1](message);
            }
           

        }

        private void PrintUpper(String message)
        {
            Console.WriteLine(message.ToUpper());
        }

        private void PrintLower(String message)
        {
            Console.WriteLine(message.ToLower());
        }
    }
}
/* https://lb.itstep.org/materials?id_form=14&id_spec=1767&lang=uk
 * Завдання 1
Створіть додаток, що відображає текстове повідомлення.
Використовуйте механізм делегатів.
Делегат повинен повертати void і приймати один параметр типу string (текст повідомлення).
Для тестування додатка створіть різні методи для виклику через делегат.
 */