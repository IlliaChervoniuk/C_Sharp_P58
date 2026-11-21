using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.lessons.Intro;        // namespace може вкладатися (через ".")
// традиційно – за іменем директорії

/// <summary>
/// Змінні та типи даних
/// </summary>
internal class VarsTypes // CapitalCamelCase – рекомендований стиль
{
    public void Run() // public – повторюється з кожним методом
    {
        Console.WriteLine("Змінні та типи даних");
        /* У C#, на відміну від C++, суттєво змінюється поняття типу даних
         * Тип даних – це об'єкт, що містить інформацію про склад типу.
         */
        int x = 10;
        System.Int32 y = x;
        int w;
        int v = default;

        object obj1 = new Object();
        Object obj2 = obj1;
        object obj3 = default;
        object obj4 = null;
        object obj5;
        obj1 = new object();
        obj2 = obj1;
    }
}