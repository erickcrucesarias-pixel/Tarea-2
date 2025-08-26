using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_2
{
    class Program
    {
        static void Main(string[] args)
        {
            double a, b, c, abc;
            Console.Write("Ingrese el primer número: ");
            a = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            b = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese el tercer número: ");
            c = Convert.ToDouble(Console.ReadLine());
            abc = (a + b + c) / 3;
            Console.WriteLine("El promedio de los 3 números es: " + abc);
        }
    }
}
