// Crea un programa que simule tirar un dado de 6 caras. El usuario elige cuántas veces tirarlo (entre 10 y 100, validado con bucle). Al finalizar todas las tiradas, muestra: la frecuencia de cada número (del 1 al 6), cuál fue el número que salió más veces, y un histograma horizontal con asteriscos, donde cada * representa una aparición. Ejemplo: 3 | ****.
using System;
using System.Linq;
class Dado
{
    static void Main()
    {
        int cantidad;

        // Validar entre 10 y 100 tiradas
        do
        {
            Console.Write("Ingrese la cantidad de tiradas (10-100): ");
        }
        while (!int.TryParse(Console.ReadLine(), out cantidad) ||
               cantidad < 10 || cantidad > 100);

        Random random = new Random();

        // Índices 0 a 5 representan los números 1 a 6
        int[] frecuencia = new int[6];

        // Simulación de las tiradas
        for (int i = 0; i < cantidad; i++)
        {
            int dado = random.Next(1, 7);
            frecuencia[dado - 1]++;
        }

        Console.WriteLine("\nFrecuencia de cada número:");

        int maxFrecuencia = frecuencia[0];
        int numeroMasFrecuente = 1;

        // Mostrar frecuencia y determinar el número más frecuente
        for (int i = 0; i < frecuencia.Length; i++)
        {
            Console.WriteLine($"{i + 1}: {frecuencia[i]}");

            if (frecuencia[i] > maxFrecuencia)
            {
                maxFrecuencia = frecuencia[i];
                numeroMasFrecuente = i + 1;
            }
        }

        // Mostrar el número que salió más veces
        Console.WriteLine($"\nNúmero que salió más veces: {numeroMasFrecuente}");
        Console.WriteLine("\nHistograma:");

        for (int i = 0; i < frecuencia.Length; i++)
        {
            string histograma =
                string.Join(" ", Enumerable.Repeat("*", frecuencia[i]));

            Console.WriteLine(
                $"{i + 1} | {histograma} ({frecuencia[i]})"
            );
        }
    }
}
