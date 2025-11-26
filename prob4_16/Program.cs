using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob4_16
{
    class Program
    {
        static void Main(string[] args)
        {

            for (int i = 1; i <= 9; i++)
            {
                for (int j = 1; j <= 9; j++)
                {
                    if (j == 9)
                    {
                        Console.WriteLine("{0}*{1}={2}", j, i, i * j);
                    }
                    else
                    {
                        Console.Write("{0}*{1}={2} ", j, i, i * j);
                    }
                }
            }
        }
    }
}
