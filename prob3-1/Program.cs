using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob3_1
{
    class Program
    {
        static void Main(string[] args)
        {
            //  数字を入力
            Console.Write("数字を入力してください。:");
            //  コンソールから数字を入力
            int suji = int.Parse(Console.ReadLine());

            Console.Write("入力された数字は ");
            Console.WriteLine(suji);

        }
    }
}