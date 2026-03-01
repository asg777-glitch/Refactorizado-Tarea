using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        int cantidadPersonas = LeerCantidadPersonas();

        for (int i = 0; i < cantidadPersonas; i++)
        {
            Console.WriteLine($"\nPersona {i + 1}");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            nombres.Add(nombre);

            int edad;

            while (true)
            {
                Console.Write("Edad: ");
                string entradaEdad = Console.ReadLine();

                if (int.TryParse(entradaEdad, out edad) && edad >= 0)
                {
                    edades.Add(edad);
                    break;
                }
                else
                {
                    Console.WriteLine("Error: ingrese una edad válida.");
                }
            }
        }

        MostrarResultados(nombres, edades);

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }

    // FUNCIÓN 1
    static int LeerCantidadPersonas()
    {
        int cantidad;

        while (true)
        {
            Console.Write("Ingrese la cantidad de personas: ");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out cantidad) && cantidad >= 1)
            {
                return cantidad;
            }
            else
            {
                Console.WriteLine("Error: ingrese un número válido mayor o igual a 1.");
            }
        }
    }

    // FUNCIÓN 2
    static bool EsMayorDeEdad(int edad)
    {
        return edad >= 18;
    }

    // PROCEDIMIENTO
    static void MostrarResultados(List<string> nombres, List<int> edades)
    {
        if (nombres.Count == 1)
        {
            Console.WriteLine("\nResultado:");
            Console.WriteLine($"{nombres[0]} - {edades[0]} años");

            if (EsMayorDeEdad(edades[0]))
            {
                Console.WriteLine("Es mayor de edad.");
            }
            else
            {
                Console.WriteLine("Es menor de edad.");
            }
        }
        else
        {
            Console.WriteLine("\nLista general:");

            for (int i = 0; i < nombres.Count; i++)
            {
                Console.WriteLine($"{nombres[i]} - {edades[i]} años");
            }

            Console.WriteLine("\nMayores de edad:");
            for (int i = 0; i < edades.Count; i++)
            {
                if (EsMayorDeEdad(edades[i]))
                {
                    Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }
            }

            Console.WriteLine("\nMenores de edad:");
            for (int i = 0; i < edades.Count; i++)
            {
                if (!EsMayorDeEdad(edades[i]))
                {
                    Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }
            }
        }
    }
}