using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob4_11
{
    class Program
    {
        static void Main(string[] args)
        {
            //  乱数の初期設定
            Random rnd = new Random();
            Console.WriteLine("5回発生させて終了");

            int w_max = 1;
            int w_min = 100;

            for (int i = 1; i <= 5; i++)
            {
                int ransu = rnd.Next(1, 101);  //  1～100の乱数を発生させる
                Console.WriteLine("出た乱数 : {0}", ransu);

                // 最大値を入れ替え
                if (ransu > w_max)
                {
                    w_max = ransu;
                }

                // 最小値を入れ替え
                if (ransu < w_min)
                {
                    w_min = ransu;
                }

            }
            Console.WriteLine("終了します");
            Console.WriteLine("最大値:{0} 最小値:{1}", w_max, w_min);
        }
    }
}
