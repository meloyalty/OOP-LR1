using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FUN
{
    internal class FUN
    {
        static void Main()
        {
            int[] Mas = new int [10];
            string Str;
            Random ran = new Random();
            Console.WriteLine("Массив имеет вид: ");
            for (int i = 0;  i < Mas.Length; i++)
            {
                Console.Write(Mas[i] = ran.Next(10, 99));
                Console.Write("\t");
            }
            Console.WriteLine();
            Str = Console.ReadLine();
            Console.WriteLine(UsFun (Mas, Str));


            ValueTuple<int, int, int, char>  UsFun(int[] mas, string str)
            {
                
                int max=0, min=1000, sum=0;
                char fletter;
                
                for (int i = 0; i < mas.Length; i++)
                {
                    if (mas[i] > max)
                    {
                        max= mas[i];
                    }
                    if (mas[i] < min)
                    {
                        min = mas[i];
                    }
                    sum =sum+mas[i];
                }
               
                fletter =  Convert.ToChar(str.Substring(0, 1));
                ValueTuple<int, int, int, char> T = (max, min, sum, fletter);
                return  T;
            }
        }
    }
}
