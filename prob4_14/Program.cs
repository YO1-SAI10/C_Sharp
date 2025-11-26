using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob4_14
{
    class Program
    {
        static void Main(string[] args)
        {
            //  乱数の初期設定
            Random rnd = new Random();
            Console.WriteLine("10回発生させて終了");

            int w_gusu = 0;
            int w_kisu = 0;

            for (int i = 1; i <= 10; i++)
            {
                int ransu = rnd.Next(1, 11);  //  1～10の乱数を発生させる
                Console.WriteLine("出た乱数 : {0}", ransu);

                // 偶数の場合
                if (ransu % 2 == 0)
                {
                    w_gusu = w_gusu + 1;
                }

                // 奇数の場合
                if (ransu % 2 != 0)
                {
                    w_kisu = w_kisu + 1;
                }
            }

            // 偶数の出力
            Console.WriteLine("偶数の出力数");
            for (int i = 1; i <= w_gusu; i++)
            {
                if (i < w_gusu)
                {
                    Console.Write("★");
                }
                else
                {
                    Console.WriteLine("★");
                }
            }

            // 奇数出力
            Console.WriteLine("奇数の出力数");
            for (int i = 1; i <= w_kisu; i++)
            {
                if (i < w_kisu)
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
