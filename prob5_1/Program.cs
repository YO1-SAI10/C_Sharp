using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob5_1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] a = new int[7];

            //乱数の初期設定
            Random rnd = new Random();

            for (int i = 0; i < a.Length; i++)
            {
                int ransu = rnd.Next(1, 11);  //1～10の乱数を発生させる
                Console.WriteLine("出た乱数 : {0}", ransu);

                a[i] = ransu;
            }

            for (int i = 0; i < a.Length; i++)
            {
                Console.Write("a[{0}]= {1} ", i, a[i]);
            }
        }
    }
}