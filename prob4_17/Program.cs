using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob4_17
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 10; i++)
            {
                for (int j = 1; j <= 10; j++)
                {
                    if (j == 10)
                    {
                        if (j <= i)
                        {
                            Console.WriteLine("■");
                        }
                        else
                        {
                            Console.WriteLine("□");
                        }
                    }
                    else
                    {
                        if (j <= i)
                        {
                            Console.Write("■");
                        }
                        else
                        {
                            Console.Write("□");
                        }
                    }
                }
            }
        }
    }
}
