using System;
using System.Collections.Generic;

namespace Act1Unidad2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidadPersonas = LeerEntero("Ingresa la cantidad de personas a clasificar: ", 1);

            // Listas para almacenar datos
            List<string> nombresTodos = new List<string>();
            List<int> edadesTodas = new List<int>();

            List<string> nombresMayores = new List<string>();
            List<int> edadesMayores = new List<int>();

            List<string> nombresMenores = new List<string>();
            List<int> edadesMenores = new List<int>();

            // Captura de datos
            for (int i = 1; i <= cantidadPersonas; i++)
            {
                Console.WriteLine($"\n--- Datos de la persona {i} ---");
                Console.Write("Nombre: ");
                string nombrePersona = Console.ReadLine();

                int edadPersona = LeerEntero("Edad: ", 0);

                nombresTodos.Add(nombrePersona);
                edadesTodas.Add(edadPersona);

                // Clasificación
                if (edadPersona >= 18)
                {
                    nombresMayores.Add(nombrePersona);
                    edadesMayores.Add(edadPersona);
                }
                else
                {
                    nombresMenores.Add(nombrePersona);
                    edadesMenores.Add(edadPersona);
                }
            }

            // Resultados
            if (cantidadPersonas == 1)
            {
                string estado = ClasificarEdad(edadesTodas[0]);
                Console.WriteLine($"\nResultado: {nombresTodos[0]} tiene {edadesTodas[0]} años y es {estado}.");
            }
            else
            {
                Console.WriteLine("\n=== Lista General de Personas ===");
                MostrarListaPersonas(nombresTodos, edadesTodas);

                if (nombresMayores.Count > 0)
                {
                    Console.WriteLine("\n--- Personas Mayores ---");
                    MostrarListaPersonas(nombresMayores, edadesMayores);
                }

                if (nombresMenores.Count > 0)
                {
                    Console.WriteLine("\n--- Personas Menores ---");
                    MostrarListaPersonas(nombresMenores, edadesMenores);
                }
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        // Función para leer un número entero válido mayor o igual a min
        static int LeerEntero(string mensaje, int min)
        {
            int valor;
            Console.Write(mensaje);
            while (!int.TryParse(Console.ReadLine(), out valor) || valor < min)
            {
                Console.WriteLine($"Error: Ingrese un número entero válido y mayor o igual a {min}.");
                Console.Write("Intente de nuevo: ");
            }
            return valor;
        }

        // Función para clasificar edad
        static string ClasificarEdad(int edad)
        {
            return (edad >= 18) ? "Mayor de edad" : "Menor de edad";
        }

        // Procedimiento para mostrar listas de nombres y edades
        static void MostrarListaPersonas(List<string> nombres, List<int> edades)
        {
            for (int i = 0; i < nombres.Count; i++)
            {
                Console.WriteLine($"{nombres[i]} - {edades[i]} años");
            }
        }
    }
}