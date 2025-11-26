using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob4_10
{
    class Program
    {
        static void Main(string[] args)
        {
            //  乱数の初期設定
            Random rnd = new Random();
            Console.WriteLine("5回発生させて終了");

            for (int i = 1; i <= 5; i++)
            {
                int ransu = rnd.Next(1, 101);  //  1～100の乱数を発生させる
                Console.WriteLine("出た乱数 : {0}", ransu);
            }
            Console.Write("終了します");
        }
    }
}
