using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_1_Мелехова
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] num = Console.ReadLine().Split(' ');
            int n = int.Parse(num[0]);
            int k1 = int.Parse(num[1]);
            int t1 = int.Parse(num[2]);
            int k2 = int.Parse(num[3]);
            int t2 = int.Parse(num[4]);

            int Petya;
            if (n % k1 == 0) { Petya = n / k1; }
            else { Petya = n / k1 + 1; }

            int brother;
            if (n % k2 == 0) { brother = n / k2; }
            else { brother = n / k2 + 1; }

            int timeP = Petya * t1;
            int timeB = brother * t2;
            if (timeP < timeB) { Console.WriteLine(timeP); }
            else { Console.WriteLine(timeB); }
        }
    }
}
