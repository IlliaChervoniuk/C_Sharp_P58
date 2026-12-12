using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Pract2
    {
        public void Start()
        {
            Console.WriteLine("Practice 2");
            StartTask2();
        }
        

            private void StartTask2()
            {
                try
                {
                    Task2();
                }
                catch (NullReferenceException ex)
                {
                    Console.WriteLine($"Execution error: {ex.Message}");
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"Procession error: {ex.Message}");
                }
            }

            private void Task2()
            {
                Console.WriteLine("Enter number and press Enter: ");
                String? numString = Console.ReadLine();
                if (numString == null)
                {
                    throw new NullReferenceException("NULL got as ReadLine");
                }

                if (numString.Length == 0)
                {
                    throw new FormatException("Empty string conversion impossible");
                }

                long res = 0;
                foreach (char c in numString)
                {
                    int digit = (int)(c - '0');
                    if (digit < 0 || digit > 1)
                    {
                        throw new FormatException($"Non-digit symbol '{c}' (code {(int)c})  detected");
                    }

                    res = res * 2 + digit;
                    if (res > int.MaxValue)
                    {
                        throw new OverflowException("Integer overflow: number too big");
                    }
                }

                Console.WriteLine($"Integer value: {res}");
            }

            private void StartTask1()
            {
                try
                {
                    Task1();
                }
                catch (NullReferenceException ex)
                {
                    Console.WriteLine($"Execution error: {ex.Message}");
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"Procession error: {ex.Message}");
                }
            }

            private void Task1()
            {
                Console.WriteLine("Enter number and press Enter: ");
                String? numString = Console.ReadLine();
                if (numString == null)
                {
                    throw new NullReferenceException("NULL got as ReadLine");
                }

                if (numString.Length == 0)
                {
                    throw new FormatException("Empty string conversion impossible");
                }

                long res = 0;
                foreach (char c in numString)
                {
                    int digit = (int)(c - '0');
                    if (digit < 0 || digit > 9)
                    {
                        throw new FormatException($"Non-digit symbol '{c}' (code {(int)c})  detected");
                    }

                    res = res * 10 + digit;
                    if (res > int.MaxValue)
                    {
                        throw new OverflowException("Integer overflow: number too big");
                    }
                }

                Console.WriteLine($"Integer value: {res}");
            }
        }
    }


//https://materials.itstep.org/content/a7e8faff-d99a-4875-9eaf-10161e71426a/uk