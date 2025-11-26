using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob3_16
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("数字を入力 : ");
            int suji = int.Parse(Console.ReadLine());
            Console.WriteLine("入力数字= {0}", suji);

            int amari_2 = suji % 2;

            int amari_3 = suji % 3;
            Console.WriteLine("２割余り= {0}, ３割余り= {1}", amari_2, amari_3);

            if (amari_2 == 0 & amari_3 != 0)
            {
                Console.WriteLine("２の倍数です。");
            }
            else if (amari_2 != 0 & amari_3 == 0)
            {
                Console.WriteLine("３の倍数です。");
            }
            else if (amari_2 == 0 & amari_3 == 0)
            {
                Console.WriteLine("２と３の公倍数です。");
            }
            else
            {
                Console.WriteLine("２または３の倍数ではありません。");
            }
        }
    }
}