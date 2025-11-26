using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob4_9
{
    class Program
    {
        static void Main(string[] args)
        {
            //  乱数の初期設定
            Random rnd = new Random();
            Console.WriteLine("値が１０の倍数が出たら終了");

            while (true)
            {
                int ransu = rnd.Next(1, 101);  //  1～100の乱数を発生させる
                Console.WriteLine("出た乱数 : {0}", ransu);

                if (ransu % 10 == 0)
                {
                    Console.Write("終了します");
                    break;
                }
            }
        }
    }
}
