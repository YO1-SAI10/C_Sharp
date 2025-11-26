using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob3_10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("文字列１を入力 : ");
            string moji1 = Console.ReadLine();
            Console.Write("文字列２を入力 : ");
            string moji2 = Console.ReadLine();
            Console.WriteLine("文字列１= {0}, 文字列２= {1}", moji1, moji2);

            if (moji1 == moji2)
            {
                Console.WriteLine("２つの文字列は等しい");
            }
            else
            {
                Console.WriteLine("２つの文字列は等しくない");
            }
        }
    }
}