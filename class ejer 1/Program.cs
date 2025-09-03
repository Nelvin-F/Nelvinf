using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace class_ejer_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // estrada (definir las bariables )
            string codigo; //juan perez  frases
            string nombre;    //20
            int edad;      //1.70
            float estatura;
            int anioNacimiento; // resta
            // float 6-9 decimales desde el punto 23123.123456789
            //double 15-17 decimales desde el punto de coma
            //decimal 28,29 decimales desde el punto de coma

            //proseso (logica ) 

            Console.WriteLine("ingresa el codigo");
            codigo = Console.ReadLine();
            Console.WriteLine("ingresa el nombre");
           nombre = Console.ReadLine();
            Console.WriteLine("ingresa el edad");
           edad =int.Parse(Console.ReadLine()); //20
            Console.WriteLine("ingresa el estatura");
           estatura = float.Parse(Console.ReadLine());//20

            anioNacimiento = 2025 - edad;
            // salida (imprimir el resultado)

            Console.WriteLine(" bienbenido");
            Console.Beep(7000, 7000);

            Console.WriteLine(nombre +": tu edad es " + edad + ", mides " + estatura + ", y Tu nacimieno es el año "+ anioNacimiento);

        }
    }
}
