using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob5_5
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] data = new int[10];

            //乱数の初期設定
            Random rnd = new Random();

            for (int i = 0; i < data.Length; i++)
            {
                int ransu = rnd.Next(1, 11);  //1～10の乱数を発生させる

                if (i != data.Length - 1)
                {
                    Console.Write("{0} ", ransu);
                }
                else
                {
                    Console.WriteLine("{0}", ransu);
                }

                data[i] = ransu;
            }

            Console.Write("3の倍数 : ");
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] %3 == 0)
                {
                    Console.Write("{0} ", data[i]);
                }
            }
            Console.WriteLine();

            Console.Write("3の倍数以外の数 : ");
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] %3 != 0)
                {
                    Console.Write("{0} ", data[i]);
                }
            }
            Console.WriteLine();
        }
    }
}
