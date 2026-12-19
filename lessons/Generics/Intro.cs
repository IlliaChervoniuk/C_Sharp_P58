using System;
using System.Collections.Generic;
using System.Text;


namespace C_Sharp_P58.Generics
{
    internal class Intro
    {
        public void Run()
        {
            Console.WriteLine("Generic - узагальнене програмування");
            Type dbl = typeof(double);
            Console.WriteLine(FirstG<int>(10,20));
            Console.WriteLine(MaxG<int>(2, 12, 1));
            Console.WriteLine(Min<int>(2, 12, 1));

        }
        
        public T FirstG<T>(T x, T y) => x;

        public T MaxG<T>(T x, T y, T z) where T : IComparable<T>
        {
            T max = x;
            if (y.CompareTo(max) > 0)
            {
                max = y;
            }
            if (z.CompareTo(max) > 0)
            {
                max = z;
            }
            return max;

        }
        public T Max<T>(params T[] args) where T : IComparable<T>
        {
            T max = args[0];
            foreach (T x in args)
            {
                if (x.CompareTo(max) > 0)
                {
                    max = x;
                }
            }

            return max;
        }
        public T Min<T>(params T[] args) where T : IComparable<T>
        {
            T min = args[0];
            foreach (T x in args)
            {
                if (x.CompareTo(min) < 0)
                {
                    min = x;
                }
            }

            return min;
        }
        
    }
}

/* Generic - узагальнене програмування
 * Можна розглядати як розвиток шаблонного (template) програмування у C++
 * Проте
 * - template швидше є "заготовкою" за якою компілятор створює копії
 *   під кожен знайдений тип даних
 * - Generic дозволяє прямо передавати тип даних без необхідності
 *   створення копій
 */
