using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_2_Мелехова
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string l1 = Console.ReadLine();
            string l2 = Console.ReadLine();
            string l3 = Console.ReadLine();

            char[] x = new char[l1.Length];

            for (int i = 0; i < l1.Length; i++)
            {
                char maxChar = l1[i];

                if (maxChar < l2[i])
                {
                    maxChar = l2[i];
                }
                else if (maxChar < l3[i])
                {
                    maxChar = l3[i];
                }

                x[i] = maxChar;
            }
            string ans = new string(x);
            Console.WriteLine(ans);
        }
    }
}
