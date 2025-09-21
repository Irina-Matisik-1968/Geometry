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
            double r, p, s, v;
            Console.Write("Введите радиус окружности: ");
            r = Convert.ToDouble(Console.ReadLine());
            p = 4 * Math.PI * r;
            Console.WriteLine($"Длина окружности = {p:F2}");
            s = Math.PI * r * r;
            Console.WriteLine($"Площадь круга = {s:F2}");
            v = 4.0/3*Math.PI * r * r*r;
            Console.WriteLine($"Объем шара = {v:F2}");
            Console.ReadKey();
        }
    }
}
