using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob4_8
{
    class Program
    {
        static void Main(string[] args)
        {
            int num = 0;
            while (num >= 0)
            {
                Console.Write("0以上の数値を入力してください : ");
                num = int.Parse(Console.ReadLine());
                if (num >= 0)
                {
                    Console.WriteLine("入力数値 = {0}", num);
                }
            }
            Console.WriteLine("終了します");
        }
    }
}
