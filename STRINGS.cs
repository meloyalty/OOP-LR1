using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strings
{
    internal class STRINGS
    {
        static void Main()
        {
            string STR1 = "MY NAME IS SCOTT";
            string STR2 = "MY NAME IS SELENA";
            Console.WriteLine(STR1.CompareTo(STR2));

            string Str1 = "FOUL HOME BLUEBERRY";            
            string Str2 = "CARD BUS A ME BOOK";
            string Str3 = "CARS WEAPON AND PARTY";
            Console.WriteLine($"Строка 1 до преобразований: {Str1}");
            Console.WriteLine($"Строка 2 до преобразований: {Str2}");
            Console.WriteLine($"Строка 3 до преобразований: {Str3}\n");
            Str2 = string.Join(" ",Str1);
            Str1 = string.Copy(Str3);
            Str1 = Str1.Insert(6, Str3.Substring(7));
            string[] StrMas = Str2.Split(' ');
            Str3 = Str3.Remove(6);
            Console.WriteLine($"Строка 1 после преобразований: {Str1}");
            Console.WriteLine($"Строка 2 после преобразований: {Str2}");
            Console.WriteLine("Вывод второй строки по словам:");
            for (int i = 0; i < StrMas.Length; i++)
            {
                Console.WriteLine(StrMas[i]);
            }
            Console.WriteLine($"Строка 3 после преобразований: {Str3}\n");

            string S1 = "";
            string S2 = null;
            Console.WriteLine($"Строка 1 до преобразований: {S1}");
            Console.WriteLine($"Строка 2 до преобразований: {S2}");
            Console.Write("Строка 1 пуста? - ");
            Console.WriteLine(String.IsNullOrEmpty(S1));
            Console.Write("Строка 2 пуста? - ");
            Console.WriteLine(String.IsNullOrEmpty(S2));
            S1 = S1.Insert(0, Str1);
            //S2 = S2.Insert(3, Str1); - Нельзя использовать методы
            S2 = S2 + Str3;
            Console.WriteLine($"Строка 1 после преобразований: {S1}");
            Console.WriteLine($"Строка 2 после преобразований: {S2}");
            Console.Write("Строка 1 пуста? - ");
            Console.WriteLine(String.IsNullOrEmpty(S1));
            Console.Write("Строка 2 пуста? - "  );
            Console.WriteLine(String.IsNullOrEmpty(S2));

            StringBuilder ST = new StringBuilder("YOU SAY WOW WOW WOW");
            Console.WriteLine($"Исходная строка: {ST}");
            ST = ST.Remove(8, 4);
            ST = ST.AppendFormat(" wow YEAH");
            ST = ST.Insert(0, "HEY ");
            Console.WriteLine($"Отформатированная строка: {ST}");
        }
    }
}
