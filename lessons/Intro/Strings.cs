using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.lessons.Intro
{
    internal class Strings
    {
        public void Run()
        {
            String str = "";
            Random rnd = new();
            const int N = 10;
            for (int i = 0; i < N; i++)
            {
                str += (char)rnd.Next(32, 127);
            }
            Console.WriteLine(str);
            
            StringBuilder sb = new();
            for (int i = 0; i < N; i++)
            {
                sb.Append((char)rnd.Next(32, 127));
            }

            str = sb.ToString();
            Console.WriteLine(str);
           
            // альтернатива (в даній задачі) – масив символів
            char[] chars = new char[N]; 
            for (int i = 0; i < N; i++) 
            { 
                chars[i] = (char)rnd.Next(32, 127); 
            } 
            str = new String(chars); 
            Console.WriteLine(str); 
            Console.WriteLine(chars.ToString());

            str = "Hello, world!";
            Console.WriteLine(str[1]);
            Console.WriteLine(str[1..10]);
            Console.WriteLine(str[..10]);
            Console.WriteLine(str[1..]);
            Console.WriteLine(str[..^1]);
            Console.WriteLine( $"Випадкове значення {rnd.Next()}");
            Console.WriteLine($"{str[..10]}**{str[10..]}");
        }

        
    }
}
/* Рядки у C# належать до незмінюваних типів (Immutable).
 * Це означає, що змінити об'єкт не можна, можна лише збудувати інший об'єкт,
 * беручі інший за джерело даних.
 * -- всі операції з рядками призводять до створення нових рядків (як об'єктів)
 * Зокрема, це робить неефективним циклічне додавання символів до рядка
 * str = ""
 * str += "1" – попереднє значення "" стає "сміттям"
 * str += "2" – у смітті вже 2 об'єкти: "" та "1"
 * str += "3" – "", "1", "12"
 * ...
 * str += "10": "", "1", "12", "123", ... "123456789" – 10 кинутих рядків загальним
 *                 розміром 45 символів
 */

