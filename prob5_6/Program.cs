using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob5_6
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] data = new int[10];

            //乱数の初期設定
            Random rnd = new Random();

            int w_sum = 0;
            int w_max = 0;
            int w_min = 11;
            int w_avg = 0;

            for (int i = 0; i < data.Length; i++)
            {
                int ransu = rnd.Next(1, 11);  //1～10の乱数を発生させる
                Console.Write("{0} ", ransu);
                data[i] = ransu;
            }
            Console.WriteLine();

            for (int i = 0; i < data.Length; i++)
            {
                w_sum = w_sum + data[i]; //合計

                if (data[i] > w_max) //最大値
                {
                    w_max = data[i];
                }

                if (data[i] < w_min) //最小値
                {
                    w_min = data[i];
                }
            }

            Console.WriteLine("最大値 : {0}", w_max);
            Console.WriteLine("最小値 : {0}", w_min);
            w_avg = w_sum / data.Length;
            Console.WriteLine("平均値 : {0}", w_avg);
        }
    }
}
