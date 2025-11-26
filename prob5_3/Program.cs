using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob5_3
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
                int ransu = rnd.Next(1, 101);  //1～100の乱数を発生させる
                Console.WriteLine("出た乱数 : {0}", ransu);

                data[i] = ransu;
            }

            Console.Write("奇数 : ");
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] % 2 != 0)
                {
                    if (i != data.Length - 1)
                    {
                        Console.Write("{0} ", data[i]);
                    }
                    else
                    {
                        Console.WriteLine("{0} ", data[i]);
                    }
                }
            }

            Console.Write("偶数 : ");
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] % 2 == 0)
                {
                    if (i != data.Length - 1)
                    {
                        Console.Write("{0} ", data[i]);
                    }
                    else
                    {
                        Console.WriteLine("{0} ", data[i]);
                    }
                }
            }
        }
    }
}
