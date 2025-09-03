using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tuples
{
    internal class TUPLES
    {
        static void Main()
        {
            ValueTuple<int, string, char, string, ulong> Tuple = (2025, "TRUMAN SHOW", '1', "KID CUDI", 1000000);
            Console.WriteLine(Tuple);
            Console.Write($"{Tuple.Item2}\t");
            Console.WriteLine(Tuple.Item4);
            Console.WriteLine();
            // Распаковка кортежа 1
            //int YEAR = (int)Tuple.Item1;
            //string ALBUM = (string)Tuple.Item2; 
            //char TOP = (char)Tuple.Item3;
            //string ARTIST = (string)Tuple.Item4;
            //ulong LISTEN  = (ulong)Tuple.Item5;
            //Console.WriteLine(YEAR);
            //Console.WriteLine(ALBUM);
            //Console.WriteLine(TOP);
            //Console.WriteLine(ARTIST);
            //Console.WriteLine(LISTEN);

            // Распаковка кортежа 2
            //(int YEAR, string ALBUM, char TOP, string ARTIST, ulong LISTEN) = Tuple;
            //Console.WriteLine(YEAR);
            //Console.WriteLine(ALBUM);
            //Console.WriteLine(TOP);
            //Console.WriteLine(ARTIST);
            //Console.WriteLine(LISTEN);

            // Распаковка кортежа 3
            //(var YEAR, var ALBUM, var TOP, var ARTIST, var LISTEN) = Tuple;
            //Console.WriteLine(YEAR);
            //Console.WriteLine(ALBUM);
            //Console.WriteLine(TOP);
            //Console.WriteLine(ARTIST);
            //Console.WriteLine(LISTEN);

            //Распаковка кортежа 4 (Использование (_))
            (_, var ALBUM, _ , var ARTIST, _) = Tuple;
            Console.WriteLine(ALBUM);
            Console.WriteLine(ARTIST);
            Console.WriteLine();


            ValueTuple<int, string, string> T1 = ( 19, "Иван", "Дворник" );
            ValueTuple<int, string, string> T2 = (18, "Павел", "Министр Хайпа" );
            Console.WriteLine(T1);
            Console.WriteLine(T2);
            Console.WriteLine($"Результат сравнения двух кортежей:  {T1.CompareTo(T2)}");

        }
    }
}
