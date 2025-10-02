using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace CiklusokFeladatsor3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int szam = 0;
            List<int> list = new List<int>();
            List<int> alma = new List<int>();
            for (int i = 0; i < 50; i++)
            {
                szam = rnd.Next(1, 100);
                list.Add(szam);
            }
            double osszeg = 0;
            int kicsi = 100;
            int nagy = 0;
            int counter = 0;
            for (int j = 0; j < list.Count; j++)
            {
                osszeg += list[j];
                if (kicsi> list[j]) {
                kicsi= list[j];
                }
                if (nagy< list[j]) { nagy=list[j]; }
                if (list[j]> 90) { alma.Add(list[j]);
                    counter += 1;
                }
            }
            double atlag = osszeg / 50;
            Console.WriteLine($"sum: {osszeg}");
            Console.WriteLine($"átlag: {atlag}");
            Console.WriteLine($"legkisebb: {kicsi}");
            Console.WriteLine($"legnagyobb: {nagy}");
            if (kicsi < 5) {
                Console.WriteLine("Van 5-nél kisebb érték");
            }
            else { Console.WriteLine("Nincs 5-nél kisebb érték."); }
            Console.WriteLine($"{counter} db 90-nél nagyobb szám van:");
            for (int j = 0; j < alma.Count; j++)
            {
                Console.WriteLine( alma[j] );
            }

        }
    }
}
