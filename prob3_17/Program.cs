using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob3_17
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("数字を入力 : ");
            int suji = int.Parse(Console.ReadLine());
            Console.WriteLine("入力数字= {0}", suji);

            int amari_2 = suji % 2;
            Console.WriteLine("２割余り= {0}", amari_2);


            if (suji >= 1 & suji <= 100)
            {
                if (suji <= 50 & amari_2 != 0)
                {
                    Console.WriteLine("50以下です。");
                }
                else if (suji > 50 & amari_2 == 0)
                {
                    Console.WriteLine("偶数です。");
                }
                else if (suji <= 50 & amari_2 == 0)
                {
                    Console.WriteLine("50以下の偶数です。");
                }
                else
                {
                    Console.WriteLine("システムエラー");
                }
            }
            else
            {
                Console.WriteLine("適切な値を入力してください。");
            }
        }
    }
}