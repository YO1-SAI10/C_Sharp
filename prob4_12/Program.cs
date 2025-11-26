using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob4_12
{
    class Program
    {
        static void Main(string[] args)
        {
            //  乱数の初期設定
            Random rnd = new Random();
            Console.WriteLine("5回発生させて終了");

            int w_kisu = 0;
            int w_gusu = 0;

            for (int i = 1; i <= 5; i++)
            {
                int ransu = rnd.Next(1, 101);  //  1～100の乱数を発生させる
                Console.WriteLine("出た乱数 : {0}", ransu);

                // 奇数のカウント
                if (ransu % 2 != 0)
                {
                    w_kisu = w_kisu + 1;
                }

                // 偶数のカウント
                if (ransu % 2 == 0)
                {
                    w_gusu = w_gusu + 1;
                }

            }
            Console.WriteLine("終了します");
            Console.WriteLine("奇数の数:{0} 偶数の数:{1}", w_kisu, w_gusu);
        }
    }
}
