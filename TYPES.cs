using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR1
{
    class Types
    {
        static void Main()
        {
            bool BOOL;
            Console.WriteLine("Введите переменную INT (Если 1, BOOL = true)");
            int INT = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"INT = {INT} ");
            BOOL = 1 == INT;
            Console.Write($"BOOL = {BOOL} \n");
            Console.WriteLine("Введите переменную SBYTE ");
            sbyte SBYTE = Convert.ToSByte(Console.ReadLine());
            Console.WriteLine($"SBYTE = {SBYTE} \n");
            Console.WriteLine("Введите переменную SHORT ");
            short SHORT = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine($"SHORT = {SHORT} \n");
            Console.WriteLine("Введите переменную LONG ");
            long LONG = Convert.ToInt64(Console.ReadLine());
            Console.WriteLine($"LONG = {LONG} \n");
            Console.WriteLine("Введите переменную BYTE ");
            byte BYTE = Convert.ToByte(Console.ReadLine());
            Console.WriteLine($"BYTE = {BYTE} \n");
            Console.WriteLine("Введите переменную USHORT ");
            ushort USHORT = Convert.ToUInt16(Console.ReadLine());
            Console.WriteLine($"USHORT = {USHORT} \n");
            Console.WriteLine("Введите переменную UINT ");
            uint UINT = Convert.ToUInt32(Console.ReadLine());
            Console.WriteLine($"UINT = {UINT} \n");
            Console.WriteLine("Введите переменную ULONG ");
            ulong ULONG = Convert.ToUInt64(Console.ReadLine());
            Console.WriteLine($"ULONG = {ULONG} \n");
            Console.WriteLine("Введите переменную FLOAT ");
            float FLOAT = Convert.ToSingle(Console.ReadLine());
            Console.WriteLine($"FLOAT = {FLOAT} \n");
            Console.WriteLine("Введите переменную DOUBLE ");
            double DOUBLE = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"DOUBLE = {DOUBLE} \n");
            Console.WriteLine("Введите символ CHAR ");
            char CHAR = (char)Console.Read();
            Console.WriteLine($"CHAR = {CHAR} \n");
            Console.WriteLine("Введите строку STRING ");
            string STRING = (string)Console.ReadLine();
            Console.WriteLine($"STRING = {STRING} \n");
            Console.WriteLine("Введите переменную DECIMAL ");
            decimal DECIMAL = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine($"DECIMAL = {DECIMAL} \n");

            byte a = 24;
            short b = a; // 1 неявное преобразование
            int c = b;  // 2 неявное преобразование
            long d = c; // 3 неявное преобразование
            float e = d; // 4 неявное преобразование
            double f = e;  // 5 неявное преобразование
            Console.WriteLine($"{a}, {b}, {c}, {d}, {e}, {f}");

            byte a1 = 13;
            short b1 = (short)a1; // 1 явное преобразование
            int c1 = (int)b1;  // 2 явное преобразование
            long d1 = (long)c1; // 3 явное преобразование
            float e1 = (float)d1; // 4 явное преобразование
            double f1 = (double)e1;  // 5 явное преобразование
            Console.WriteLine($"{a1}, {b1}, {c1}, {d1}, {e1}, {f1}");

            short El1 = 32;
            Object Pack1 = El1; //Пак1
            int UnPack1 = (int)(short)El1;//Распак1
            int El2 = UnPack1;
            Object Pack2 = El2;//Пак2
            UInt32 UnPack2 = (UInt32)(int)El2;//Распак2
            Int64 El3 = UnPack2;
            Object Pack3 = El3;//Пак3
            double UnPack3 = (double)(Int64)El3;//Распак3

            var Per1 = 1131883371;
            Console.WriteLine(Per1.GetType());
            Int64 Per2 = (Int64)Per1;
            Console.WriteLine(Per2.GetType());

            int? N1 = null;
            Console.WriteLine($"N1 не принимает значения? - {N1.HasValue}, N1 = {N1}");
            int? N2 = 133;
            Console.WriteLine($"N2 не принимает значения? - { N2.HasValue}, N2 = {N2}");
            int N3 = N2.Value;
            Console.WriteLine($"N3 = N2 = {N3}");

            //var Err = 13.3F;
            //Err = 1.313;
        }
      
    }
}
