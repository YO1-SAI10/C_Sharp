using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob5_13
{
    class Program
    {
        static void Main(string[] args)
        {
            //乱数の初期設定
            Random rnd = new Random();

            //配列数
            int i_cnt = 3;
            int j_cnt = 3;

            //データ配列
            int[,] data = new int[i_cnt, j_cnt];

            //ワーク
            int w_max = -1;
            int w_min = 10;

            //乱数の格納
            for (int i = 0; i < i_cnt; i++)
            {
                for (int j = 0; j < j_cnt; j++)
                {
                    int ransu = rnd.Next(0, 10);  //0～9の乱数を発生させる
                    Console.Write("{0} ", ransu);

                    data[i, j] = ransu;

                    //最大値
                    if (ransu > w_max)
                    {
                        w_max = ransu;
                    }

                    //最小値
                    if (ransu < w_min)
                    {
                        w_min = ransu;
                    }
                }
            }
            Console.WriteLine();
            Console.WriteLine();

            //配列の出力
            for (int i = 0; i < i_cnt; i++)
            {
                for (int j = 0; j < j_cnt; j++)
                {
                    Console.Write("{0} ", data[i, j]);
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            Console.WriteLine("最大値 : {0}", w_max);
            Console.WriteLine("最小値 : {0}", w_min);
        }
    }
}
