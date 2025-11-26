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
            Console.Write("点数を入力 : ");
            int tensu = int.Parse(Console.ReadLine());
            Console.WriteLine("入力点数= {0}", tensu);

            if (tensu >= 1 & tensu <= 100)
            {
                if (tensu >= 80)
                {
                    Console.WriteLine("優");
                }
                else if (tensu < 80 & tensu >= 70)
                {
                    Console.WriteLine("良");
                }
                else if (tensu < 70 & tensu >= 60)
                {
                    Console.WriteLine("可");
                }
                else if (tensu < 60)
                {
                    Console.WriteLine("不可");
                }
                else
                {
                    Console.WriteLine("システムエラー");
                }
            }
            else
            {
                Console.WriteLine("範囲外");
            }
        }
    }
}