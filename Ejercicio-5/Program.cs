// Desarrolla un programa con menú que permita al usuario: (1) Ingresar una frase, (2) Ver cuántas vocales tiene, (3) Ver cuántas consonantes tiene, (4) Ver cuántas palabras tiene, (5) Salir. El programa debe ignorar espacios, números y signos de puntuación al contar. El menú se repite hasta que el usuario elija salir, y siempre trabaja sobre la última frase ingresada.
using System;

class AnalizadorDeFrases
{
    static void Main()
    {
        string frase = "";

        while (true)
        {
            Console.WriteLine("\n===== MENÚ =====");
            Console.WriteLine("1. Ingresar frase");
            Console.WriteLine("2. Contar vocales");
            Console.WriteLine("3. Contar consonantes");
            Console.WriteLine("4. Contar palabras");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");

            int opcion;

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opción inválida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    // Guarda la nueva frase
                    Console.Write("Ingrese una frase: ");
                    frase = Console.ReadLine();
                    break;

                case 2:
                    // Cuenta las vocales
                    int vocales = 0;

                    foreach (char c in frase.ToLower())
                    {
                        if ("aeiouáéíóú".Contains(c))
                        {
                            vocales++;
                        }
                    }

                    Console.WriteLine($"Cantidad de vocales: {vocales}");
                    break;

                case 3:
                    // Cuenta las consonantes
                    int consonantes = 0;

                    foreach (char c in frase.ToLower())
                    {
                        if (char.IsLetter(c) &&
                            !"aeiouáéíóú".Contains(c))
                        {
                            consonantes++;
                        }
                    }

                    Console.WriteLine($"Cantidad de consonantes: {consonantes}");
                    break;

                case 4:
                    // Cuenta palabras ignorando espacios extras
                    if (string.IsNullOrWhiteSpace(frase))
                    {
                        Console.WriteLine("Cantidad de palabras: 0");
                    }
                    else
                    {
                        string[] palabras = frase.Split(
                            ' ',
                            StringSplitOptions.RemoveEmptyEntries);

                        Console.WriteLine(
                            $"Cantidad de palabras: {palabras.Length}");
                    }
                    break;

                case 5:
                    Console.WriteLine("Programa finalizado.");
                    return;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }
}