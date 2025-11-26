using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob3_14
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("数字１を入力 : ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("数字２を入力 : ");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine("入力数字１= {0}, 入力数字２= {1}", a, b);

            if ((a >= 1 & a <= 10) & (b >= 1 & b <= 10))
            {
                if (a > b)
                {
                    Console.WriteLine("aのほうが大きいです。");
                }
                else if (b > a)
                {
                    Console.WriteLine("bのほうが大きいです。");
                }
                else
                {
                    Console.WriteLine("等しいです。");
                }
            }
            else
            {
                Console.WriteLine("範囲外です");
            }
        }
    }
}