using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S3_3384
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Solicitar e imprimir el nombre, la edad y la estatura de un alumno.
            //entrada(declararar variables)
            String nombre;
            int edad,anio;
            float estatura;
            //Proceso(logica)
            Console.WriteLine("Ingrese su nombre: ");
            nombre=Console.ReadLine();
            Console.Beep(500,3000);
            Console.WriteLine("Ingrese su edad: ");
            edad = int.Parse(Console.ReadLine());
            Console.Beep(1000, 2000);
            Console.WriteLine("Ingrese su estatura");
            estatura = float.Parse(Console.ReadLine());
            Console.Beep(1200, 2000);
            anio = DateTime.Now.Year-edad;

            //Salida(mostrar los resultados)
            Console.WriteLine("Su nombre es: " + nombre);
            Console.WriteLine("Su edad es: " + edad);
            Console.WriteLine("Su estatura es: " + estatura);
            Console.WriteLine("Su año de nacimiento es: " + anio);
         
            Console.ReadKey();
        }
    }
}
