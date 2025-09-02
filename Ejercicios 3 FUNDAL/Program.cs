using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios_3_FUNDAL
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }

        static void ejer1()
        {
            Console.WriteLine("Ingresa tu nombre: ");
            string nombre = Console.ReadLine();
            Console.WriteLine("Ingresa tu carrera: ");
            string carrera = Console.ReadLine();

            Console.WriteLine($"\n {nombre}, bienvenido al curso de Fundamentos de Algoritmos de la carrera {carrera});
        }

        static void ejer2()
        {
            Console.WriteLine("Ingresa tu nombre: ");
            string nombre = Console.ReadLine();

            Console.WriteLine($"\", {nombre}, "\")
        }

        static void ejer3()
        {
            Console.WriteLine("Ingrese el primer número entero: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo número entero: ");
            int num2 = int.Parse(Console.ReadLine());

            if (num2 = 0) {
                Console.WriteLine("No se puede dividir entre 0")
                    }
            else {

                Console.WriteLine("Suma: ", num1 + num2);
                Console.WriteLine("Resta: ", num1 - num2);
                Console.WriteLine("Multiplicación: ", num1 * num2);
                Console.WriteLine("División: ", num1 / num2);
            }
            
        }

        static void ejer4()
        {
            Console.WriteLine("Ingresa un número decimal: ");
            double num = double.Parse(Console.ReadLine());

            Console.WriteLine($"Raíz cuadrada: {Math.Sqrt(num)}");

        }

        static void ejer5()
        {

        }

        static void ejer6()
        {

        }
    }
}
