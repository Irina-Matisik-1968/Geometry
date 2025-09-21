using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Geometry
{
    class Program
    {
        static void Main(string[] args)
        {
            double r, p;
            Console.Write("Введите радиус окружности: ");
            r = Convert.ToDouble(Console.ReadLine());
            p = 4 * Math.PI * r;
            Console.WriteLine($"Длина окружности = {p:F2}");
            Console.ReadKey();
        }
    }
}
