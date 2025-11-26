using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob3_3
{
    class Program
    {
        static void Main(string[] args)
        {
            //  数字を入力
            Console.Write("数字を入力してください。:");
            //  コンソールから数字を入力
            int suji = int.Parse(Console.ReadLine());

            if (suji > 30 & suji <= 70)
            {
                Console.WriteLine("30より大きく70以下です");
            }
        }
    }
}