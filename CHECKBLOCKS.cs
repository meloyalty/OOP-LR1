using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckBlocks
{
    internal class CHECKBLOCKS
    {
        static void Main()
        {
            int UsFun1 ()
            {
                int Check = int.MaxValue;
                int CH;
                checked
                {
                     CH = Check + 1;
                }
                return CH;
            }
            int UsFun2()
            {
                int Uncheck = int.MaxValue;
                int UCH;
                unchecked
                {
                    UCH = Uncheck + 1;
                }
                return UCH;
            }

            Console.WriteLine($"Результат функции с блоком checked: {UsFun1()}");
            Console.WriteLine($"Результат функции с блоком unchecked: {UsFun2()}");

        }
    }
}
