using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_3_Мелехова
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            string[] boyT = Console.ReadLine().Split(' ');
            int[] boys = new int[n];
            for (int i = 0; i < n; i++) 
            {
                boys[i] = int.Parse(boyT[i]);
            }

            int m = int.Parse(Console.ReadLine());
            string[] girlT = Console.ReadLine().Split(' ');
            int[] girls = new int[m];
            for (int i = 0; i < m; i++)
            {
                girls[i] = int.Parse(girlT[i]);
            }
            Array.Sort(boys);
            Array.Sort(girls);
            int girlI = 0;
            int boyI = 0;
            int kol = 0;

            while (boyI < n && girlI < m)
            {
                if (boys[boyI] > girls[girlI])
                {
                    kol++;
                    boyI++;
                    girlI++;
                }
                else
                {
                    boyI++;
                }
            }
            Console.WriteLine(kol);
            Console.ReadLine();
        }
    }
}
