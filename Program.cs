using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTestingForJenkins
{
    internal class Program
    {
        public int Add(int a,int b)
        {
            int c = a + b;
            return c;
        }
        public int Sub(int a, int b)
        {
            int c = a - b;
            return c;
        }
        public int Mul(int a, int b)
        {
            int c = a * b;
            return c;
        }
        public int Div(int a, int b)
        {
            int c = a / b;
            return c;
        }
        static void Main(string[] args)
        {
        }
    }
}
