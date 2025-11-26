using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob5_9
{
    class Program
    {
        static void Main(string[] args)
        {
            //乱数の初期設定
            Random rnd = new Random();

            //配列数
            int h_cnt = 10;

            //データ配列
            int[] over = new int[h_cnt];  //50以上
            int[] under = new int[h_cnt]; //50未満

            int over_cnt = 0;
            int under_cnt = 0;

            //0の数カウンタ
            int w_zero = 0;

            //乱数の格納
            for (int i = 0; i < h_cnt; i++)
            {
                int ransu = rnd.Next(0, 101);  //-10～10の乱数を発生させる
                Console.Write("{0} ", ransu);

                //50以上の格納
                if (ransu >= 50)
                {
                    over[over_cnt] = ransu;
                    over_cnt = over_cnt + 1;
                }

                //50未満の格納
                if (ransu < 50)
                {
                    under[under_cnt] = ransu;
                    under_cnt = under_cnt + 1;
                }

                //0のカウント
                if (ransu == 0)
                {
                    w_zero = w_zero + 1;
                }
            }
            Console.WriteLine();
            Console.WriteLine();

            //50以上の出力
            Console.Write("50以上の数 : ");
            for (int i = 0; i <= over_cnt - 1; i++)
            {
                if (over[i] != null)
                {
                    Console.Write("{0} ", over[i]);
                }
            }
            Console.WriteLine();

            //50未満の出力
            Console.Write("50未満の数 : ");
            for (int i = 0; i <= under_cnt - 1; i++)
            {
                if (under[i] != null)
                {
                    Console.Write("{0} ", under[i]);
                }
            }
            Console.WriteLine();

            Console.WriteLine("0の個数 : {0}個", w_zero);
            Console.WriteLine();
        }
    }
}
