using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MyConsole
{

    internal class Program
    {
        static List<decimal> levels = new List<decimal>();
        static void Main(string[] args)
        {

            WriteLine();

            Console.WriteLine("Задайте нижнюю цену: ");

            string str = Console.ReadLine();

            decimal priceDoun = decimal.Parse(str);

            Console.WriteLine("Задайте верхнюю цену: ");

            str = Console.ReadLine();

            decimal priceUp = decimal.Parse(str);

            Console.WriteLine("Введите шаг уровня: ");

            str = Console.ReadLine();

            decimal stepLevel = decimal.Parse(str);

            int contLevels = Convert.ToInt32((priceUp - priceDoun) / stepLevel);

            decimal priceLevel = priceUp;

            for (int i = 0; i < contLevels; i++)
            {

                levels.Add(priceLevel);
                priceLevel -= stepLevel;

            }

            WriteLine();

            Console.ReadLine();
             }
           // пробный комментарий
           // второй комментарий
           // одолел зараза
        static void WriteLine()
             {
               
                for (int i = 0; i < levels.Count; i++)
                {
                    Console.WriteLine(levels[i]);
                }
           Console.WriteLine("Количество элементов в списке: " + levels.Count.ToString()); 
        }
    }
}
