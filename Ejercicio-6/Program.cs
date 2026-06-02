// Escribe un programa que solicite al usuario un número entre 1 y 9 y construya una pirámide centrada con ese número de filas. Por ejemplo, si el usuario ingresa 5, se generará una pirámide de 5 filas. El programa permitirá al usuario generar otra pirámide y repite el proceso.
using System;
class PiramideNumerica
{
    static void Main()
    {
        string respuesta;

        do
        {
            int filas;

            // Validar número entre 1 y 9
            do
            {
                Console.Write("Ingrese un número entre 1 y 9: ");
            }
            while (!int.TryParse(Console.ReadLine(), out filas) ||
                   filas < 1 || filas > 9);

            Console.WriteLine();

            // Generar la pirámide
            for (int i = 1; i <= filas; i++)
            {
                // Espacios para centrar
                Console.Write(new string(' ', filas - i));

                // Parte ascendente
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j);
                }

                // Parte descendente
                for (int j = i - 1; j >= 1; j--)
                {
                    Console.Write(j);
                }

                Console.WriteLine();
            }

            Console.Write("\n¿Desea generar otra pirámide? (s/n): ");
            respuesta = Console.ReadLine().Trim().ToLower();

            Console.WriteLine();

            //Vuelve a crear otra pirámide
        } while (respuesta == "s");

        Console.WriteLine("Programa finalizado.");
    }
}