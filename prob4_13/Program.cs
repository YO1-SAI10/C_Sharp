using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob4_13
{
    class Program
    {
        static void Main(string[] args)
        {
            //  乱数の初期設定
            Random rnd = new Random();
            Console.WriteLine("10回発生させて終了");

            int w_ijo = 0;
            int w_miman = 0;

            for (int i = 1; i <= 10; i++)
            {
                int ransu = rnd.Next(1, 11);  //  1～10の乱数を発生させる
                Console.WriteLine("出た乱数 : {0}", ransu);

                // 5以上の場合
                if (ransu >= 5)
                {
                    w_ijo = w_ijo + 1;
                }

                // 5未満の場合
                if (ransu < 5)
                {
                    w_miman = w_miman + 1;
                }
            }

            // 5以上出力
            Console.WriteLine("5以上の出力数");
            for (int i = 1; i <= w_ijo; i++)
            {
                if (i < w_ijo)
                {
                    Console.Write("★");
                }
                else
                {
                    Console.WriteLine("★");
                }
            }

            // 5未満出力
            Console.WriteLine("5未満の出力数");
            for (int i = 1; i <= w_miman; i++)
            {
                if (i < w_miman)
                {
                    Console.Write("☆");
                }
                else
                {
                    Console.WriteLine("☆");
                }
            }
        }
    }
}
