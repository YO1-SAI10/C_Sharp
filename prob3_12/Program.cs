using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob3_12
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("数字を入力 : ");
            int suji = int.Parse(Console.ReadLine());
            Console.WriteLine("入力数字= {0}", suji);

            if (suji < 0)
            {
                Console.WriteLine("負の値です");
            }
            else if (suji > 0)
            {
                Console.WriteLine("正の値です");
            }
            else
            {
                Console.WriteLine("0です");
            }
        }
    }
}