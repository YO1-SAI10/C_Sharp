using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob5_8
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] data = new int[5];

            //乱数の初期設定
            Random rnd = new Random();

            int w_big = 0;
            int w_small = 0;
            int w_zero = 0;

            for (int i = 0; i < data.Length; i++)
            {
                int ransu = rnd.Next(-10, 11);  //-10～10の乱数を発生させる
                Console.Write("{0} ", ransu);
                data[i] = ransu;
            }
            Console.WriteLine();
            Console.WriteLine();

            for (int i = 0; i < data.Length; i++)
            {
                //0より大きい数
                if (data[i] > 0)
                {
                    w_big = w_big + 1;
                }
                //0より小さい数
                if (data[i] < 0)
                {
                    w_small = w_small + 1;
                }
                //0の個数
                if (data[i] == 0)
                {
                    w_zero = w_zero + 1;
                }
            }
            Console.WriteLine("0より大きい数 : {0}個", w_big);
            Console.WriteLine("0より小さい数 : {0}個", w_small);
            Console.WriteLine("0の個数 : {0}個", w_zero);
            Console.WriteLine();
        }
    }
}
