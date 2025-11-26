using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob3_13
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("数字を入力 : ");
            int suji = int.Parse(Console.ReadLine());
            Console.WriteLine("入力数字= {0}", suji);

            switch (suji)
            {
                case 1:
	                Console.WriteLine("グー");
                    break;
                case 2:
	                Console.WriteLine("チョキ");
                    break;
                case 3:
	                Console.WriteLine("パー");
                    break;
                default:
                    Console.WriteLine("正しい値ではありません");
                    break;
            }
        }
    }
}