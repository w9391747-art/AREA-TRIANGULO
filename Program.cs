using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AREA_TRIANGULO
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la base del triangulo: ");
            double baseTriangulo = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese la altura del triangulo: ");
            double alturaTriangulo = Convert.ToDouble(Console.ReadLine());

            double area = (baseTriangulo * alturaTriangulo) / 2;
            Console.WriteLine($"El area del triangulo es: {area}");

            Console.WriteLine("Presione cualquier boton para salir...");
            Console.ReadKey();

        }
    }
}
