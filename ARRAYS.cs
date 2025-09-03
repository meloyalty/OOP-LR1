using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays
{
    internal class ARRAYS
    {
        static void Main()
        {
            Random random = new Random();
            int[,] Matrix = new int[3, 3] ; // Работа с матрицей
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Matrix[i, j] = random.Next(10,99);
                    Console.Write($"{ Matrix[i, j]}\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            Console.WriteLine("Изначальный массив строк"); // Массив строк
            string[] StrArr = { "FUTURE", "METRO", "WEEKEND" };
            foreach (String element in StrArr)
            {
                Console.WriteLine(element);
            }
            Console.WriteLine("Форматированный массив строк");
            StrArr[1] = "KID";
            foreach (String element in StrArr)
            {
                Console.WriteLine(element);
            }
            Console.WriteLine($"Длина массива: { StrArr.Length}");

            int[][] ArrStep = new int [3][]; // Ступеньчатый массив
            ArrStep[0] = new int [2];
            ArrStep[1] = new int[3];
            ArrStep[2] = new int[4];
            Console.WriteLine ("\nВведите элементы массива: ");
            for (int i=0; i<ArrStep.Length; i++)
            {
                for (int j =0; j < ArrStep[i].Length; j++)
                {
                    ArrStep[i][j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            Console.WriteLine("Массив имеет вид:");
            foreach (int[] i in ArrStep)
            {
                foreach (int j in i)
                {
                    Console.Write($"{j}\t");
                }
                Console.WriteLine("\n");
            }

            var MatrixV = Matrix; //  Использование нетипизированных переменных
            Console.WriteLine(MatrixV.GetType());
            var ArrStr = StrArr[1];
            Console.WriteLine(ArrStr.GetType());
        }
    }
}
