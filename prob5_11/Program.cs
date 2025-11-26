using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob5_11
{
    class Program
    {
        static void Main(string[] args)
        {
            //乱数の初期設定
            Random rnd = new Random();

            //配列数
            int h_cnt = 5;

            //データ配列
            int[] under = new int[h_cnt];  //0以上60未満
            int[] middle = new int[h_cnt]; //60以上80未満
            int[] over = new int[h_cnt];   //80以上

            int under_cnt = 0;
            int middle_cnt = 0;
            int over_cnt = 0;

            //乱数の格納
            for (int i = 0; i < h_cnt; i++)
            {
                int ransu = rnd.Next(1, 101);  //1～100の乱数を発生させる
                Console.Write("{0} ", ransu);

                //0以上60未満
                if (ransu >= 0 & ransu < 60)
                {
                    under[under_cnt] = ransu;
                    under_cnt = under_cnt + 1;
                }

                //60以上80未満
                if (ransu >= 60 & ransu < 80)
                {
                    middle[middle_cnt] = ransu;
                    middle_cnt = middle_cnt + 1;
                }

                //80以上
                if (ransu >= 80)
                {
                    over[over_cnt] = ransu;
                    over_cnt = over_cnt + 1;
                }

            }
            Console.WriteLine();
            Console.WriteLine();

            //0以上60未満の出力
            Console.Write("0以上60未満 : ");
            for (int i = 0; i <= under_cnt - 1; i++)
            {
                if (under[i] != null)
                {
                    Console.Write("{0} ", under[i]);
                }
            }
            Console.WriteLine();

            //60以上80未満の出力
            Console.Write("60以上80未満 : ");
            for (int i = 0; i <= middle_cnt - 1; i++)
            {
                if (middle[i] != null)
                {
                    Console.Write("{0} ", middle[i]);
                }
            }
            Console.WriteLine();

            //80以上の出力
            Console.Write("80以上 : ");
            for (int i = 0; i <= over_cnt - 1; i++)
            {
                if (over[i] != null)
                {
                    Console.Write("{0} ", over[i]);
                }
            }
            Console.WriteLine();
        }
    }
}