using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int cantidadPersonas;

        // 1 y 2. Solicitar cantidad y validar
        while (true)
        {
            Console.Write("Ingrese la cantidad de personas: ");
            if (int.TryParse(Console.ReadLine(), out cantidadPersonas) && cantidadPersonas >= 1)
            {
                break;
            }
            Console.WriteLine("Valor inválido. Debe ingresar un número mayor o igual a 1.");
        }

        // Listas obligatorias según la práctica
        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        // 3 y 4. Solicitar nombre y edad con validación
        for (int i = 0; i < cantidadPersonas; i++)
        {
            Console.WriteLine($"\nPersona #{i + 1}");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            nombres.Add(nombre);

            int edad;
            while (true)
            {
                Console.Write("Edad: ");
                if (int.TryParse(Console.ReadLine(), out edad) && edad >= 0)
                {
                    edades.Add(edad);
                    break;
                }
                Console.WriteLine("Edad inválida. Ingrese un número válido.");
            }
        }

        // 5. Caso especial: solo una persona
        if (cantidadPersonas == 1)
        {
            Console.WriteLine("\n--- Resultado ---");
            Console.WriteLine($"Nombre: {nombres[0]}");

            if (edades[0] >= 18)
                Console.WriteLine("Es mayor de edad.");
            else
                Console.WriteLine("Es menor de edad.");

            return;
        }

        // 6. Caso general (dos o más personas)

        // 6.1 Lista general
        Console.WriteLine("\n--- Lista General ---");
        for (int i = 0; i < cantidadPersonas; i++)
        {
            Console.WriteLine($"{nombres[i]} - {edades[i]} años");
        }

        // 6.2 Clasificación
        List<string> mayores = new List<string>();
        List<string> menores = new List<string>();

        for (int i = 0; i < cantidadPersonas; i++)
        {
            if (edades[i] >= 18)
                mayores.Add($"{nombres[i]} - {edades[i]} años");
            else
                menores.Add($"{nombres[i]} - {edades[i]} años");
        }

        // 6.3 Mostrar solo listas con datos
        if (mayores.Count > 0)
        {
            Console.WriteLine("\n--- Mayores de Edad ---");
            foreach (string persona in mayores)
            {
                Console.WriteLine(persona);
            }
        }

        if (menores.Count > 0)
        {
            Console.WriteLine("\n--- Menores de Edad ---");
            foreach (string persona in menores)
            {
                Console.WriteLine(persona);
            }
        }
    }
}
