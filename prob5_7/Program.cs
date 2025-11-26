using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob5_7
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] data = new int[5];

            //乱数の初期設定
            Random rnd = new Random();

            int w_sum = 0;
            int w_avg = 0;

            for (int i = 0; i < data.Length; i++)
            {
                int ransu = rnd.Next(1, 11);  //1～10の乱数を発生させる
                Console.Write("{0} ", ransu);
                data[i] = ransu;
            }
            Console.WriteLine();
            Console.WriteLine();

            for (int i = 0; i < data.Length; i++)
            {
                w_sum = w_sum + data[i]; //合計
            }
            w_avg = w_sum / data.Length;
            Console.WriteLine("合計値 : {0}", w_sum);
            Console.WriteLine("平均値 : {0}", w_avg);
            Console.WriteLine();

            //平均値より大きい数
            Console.Write("平均値より大きい数 : ");
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] > w_avg)
                {
                    Console.Write("{0} ", data[i]);
                }
            }
            Console.WriteLine();

            //平均値より小さい数
            Console.Write("平均値より小さい数 : ");
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] < w_avg)
                {
                    Console.Write("{0} ", data[i]);
                }
            }
            Console.WriteLine();
        }
    }
}
