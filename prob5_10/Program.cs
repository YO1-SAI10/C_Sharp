using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob5_10
{
    class Program
    {
        static void Main(string[] args)
        {
            //乱数の初期設定
            Random rnd = new Random();

            //配列数
            int h_cnt = 7;

            //データ配列
            int[] data = new int[h_cnt];

            //乱数の格納
            for (int i = 0; i < h_cnt; i++)
            {
                int ransu = rnd.Next(1, 11);  //1～10の乱数を発生させる
                Console.Write("{0} ", ransu);

                data[i] = ransu;
            }
            Console.WriteLine();
            Console.WriteLine();

            for (int i = 0; i < h_cnt; i++)
            {
                for (int j = 1; j <= data[i]; j++)
                {
                    Console.Write("★");
                }
                Console.WriteLine();
            }
        }
    }
}
