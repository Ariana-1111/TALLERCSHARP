using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clase_semana_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Escribir Mensaje
            Console.WriteLine("Bienvenido a C#");

            //Definir Variables --
            int a, b, producto;

            //--Entrada de Datos
            Console.WriteLine("Ingrese Primer Numero");

            //Guardar valor de la consola
            a = int.Parse(Console.ReadLine());
            //a = Convert.ToInt32(Console.ReadLine());
            //a = int.TryParce(Console.ReadLine()); //Bloolean True o False

            Console.WriteLine("Ingrese Primer Numero");
            //Guardar valor de la consola
            b = Convert.ToInt32(Console.ReadLine());
            //a = int.TryParce(Console.ReadLine()); //Bloolean True o False

            //-- Proceso --
            producto = a * b;

            //Salida de Datos
            Console.WriteLine("El producto es: " + producto + 2);
            Console.WriteLine($"El producto de {a} * {b} = {producto + 2}");

            //Detener pantalla para mostrar el resultado
            Console.ReadKey();
        }
    }
}
