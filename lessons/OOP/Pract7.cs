using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.OOP
{
    internal class Pract7
    {
        public void Run()
        {
            Array arr = new() { Data = [6, 2, 0, 3, 1, 5, 4 ] };
            String addon;
            
            if (arr is IMath math)
            {
                addon =
                    ($" min: {math.Min()}, max: {math.Max()}, avg: {math.Avg()}, includes 3: {math.Search(3)}, includes 7: {math.Search(7)}");
            }
            else addon = "-- END OF MESSAGE --";
            if (arr is IOutput otp)
            {
                otp.Show();
                Console.WriteLine();
                otp.Show(addon);
                Console.WriteLine();

            } 
            else
            {
                Console.WriteLine("Object does not implement IOutput");
            }
            if (arr is ISort srt)
            {
                Console.WriteLine();
                Console.WriteLine("1. Descending ");
                Console.WriteLine("2. Ascending ");
                int c = Convert.ToInt32(Console.ReadLine());
                switch (c)
                {
                    case 1:
                    case 2:
                        srt.SortByParam(c == 1);
                        arr.Show();
                        Console.WriteLine();
                        break;
                    default:
                        Console.WriteLine("Incorrect");
                        break;
                }
            }
            

        }
    }

    interface IOutput
    {
        void Show();
        void Show(String addon);
    }

    interface IMath
    {
        int Max();
        int Min();
        float Avg();
        bool Search(int valueToSearch);
    }

    interface ISort
    {
        void SortAsc();
        void SortDesc();
        void SortByParam(bool isAsc);
    }

    class Array : IOutput, IMath, ISort
    {
        public int[] Data { get; set; } = [];
        
        public int Max() => Data.Max();

        public int Min() => Data.Min();

        public void SortAsc()
        {
            Data.Sort();
        }

        public void SortDesc()
        {
            Data.Sort((a,b) => b.CompareTo(a));
        }

        public void SortByParam(bool isAsc)
        {
            if (isAsc) SortAsc(); else SortDesc();
        }

        public float Avg()
        {
            return (float)Data.Average();
        }

        public bool Search(int valueToSearch) =>
            Data.Any(x => x == valueToSearch);
        public void Show()
        {
            Console.Write(String.Join(", ", Data));
        }

        public void Show(string addon)
        {
            Show();
            Console.Write(addon);
        }
        
        
    }
}

