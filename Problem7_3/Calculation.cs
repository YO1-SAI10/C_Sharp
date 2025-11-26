using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem7_3
{
    internal class Calculation
    {
        //>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
        private int number1;
        private int number2;

        //  加算（メソッド）
        public int Add()
        {
            return number1 + number2;
        }
        //  減算（メソッド）
        public int Sub()
        {
            return number1 - number2;
        }

        //  一つ目の数値を設定
        public int Number1
        {
            set { number1 = value; }
            get { return number1; }
        }
        //  二つ目の数値を設定
        public int Number2
        {
            set { number2 = value; }
            get { return number2; }
        }
        //<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<
    }
}
