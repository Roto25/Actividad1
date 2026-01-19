using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el numero de alumnos:");
            int numAlumnos = int.Parse(Console.ReadLine());

            double cminima = 0;
            double cmaxima = 10;

            for (int i = 1; i<= numAlumnos; i++)
            {
                Console.WriteLine("\nNombre del alumno:");
                string nombre=Console.ReadLine();

                double sumacal=0;
                string resumen = " ";

                for (int j = 1; j <= 3; j++) 
                {
                    Console.WriteLine("Nombre de la materia" + j + ":");
                    string materia=Console.ReadLine();
                    Console.Write("Calificacion:");
                    double calificacion= double.Parse(Console.ReadLine());

                    sumacal+=calificacion;
                    resumen += "Materia:" + materia + " |calificacion:" + calificacion + "\n";
                }
                double prom = sumacal / 3;

                Console.WriteLine("Alumno:" + nombre);
                Console.WriteLine(resumen);
                Console.WriteLine("Promedio General:" + prom);

                if (prom > cmaxima)
                    cmaxima = prom;

                if (prom < cminima)
                    cminima = prom;
                
                if (prom >= 9)
                {
                    Console.WriteLine("Calificacion Alta");
                }
                else if (prom >= 6 && prom <=8)
                {
                    Console.WriteLine("Calificacion Promedio");
                }
                else
                {
                    Console.WriteLine("Clificacion Baja");
                }

                     
            }
            Console.WriteLine("Calificacion mas alta:" + cmaxima);
            Console.WriteLine("Calificacion mas baja:" + cminima);

        }
    }
}
