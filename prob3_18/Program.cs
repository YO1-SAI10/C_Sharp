using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob3_18
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("気温を入力 : ");
            int kion = int.Parse(Console.ReadLine());

            if (kion >= -10 & kion <= 35)
            {
                Console.WriteLine("摂氏{0}度", kion);

                if (kion >= 30)
                {
                    Console.WriteLine("真夏日です。");
                }
                else if (kion >= 25 & kion < 30)
                {
                    Console.WriteLine("夏日です。");
                }
                else if (kion < 0)
                {
                    Console.WriteLine("真冬日です。");
                }
            }
            else
            {
                Console.WriteLine("適切な値を入力してください。");
            }
        }
    }
}