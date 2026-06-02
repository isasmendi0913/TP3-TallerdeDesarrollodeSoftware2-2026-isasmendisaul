//  Crea un programa con un menú que se repita hasta que el usuario elija "Salir". Las opciones deben ser: (1) Kilómetros a millas, (2) Celsius a Fahrenheit, (3) Kilogramos a libras, (4) Salir. En cada opción se solicita el valor a convertir y se muestra el resultado. Si el usuario ingresa una opción inválida, se muestra un mensaje de error y se vuelve a mostrar el menú.
using System;
class MenuConversion
{
    static void Main()
    {
        int opcion;
        do
        {
            // Mostrar el menú
            Console.WriteLine("Menú de Conversión:");
            Console.WriteLine("1. Kilómetros a millas");
            Console.WriteLine("2. Celsius a Fahrenheit");
            Console.WriteLine("3. Kilogramos a libras");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
            // Leer la opción del usuario
            if (int.TryParse(Console.ReadLine(), out opcion))
            {
                // Procesar la opción seleccionada
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese los kilómetros: ");
                        if (double.TryParse(Console.ReadLine(), out double km))
                        {
                            double millas = km * 0.621371;
                            Console.WriteLine($"{km} kilómetros son {millas} millas.");
                        }
                        else
                        {
                            Console.WriteLine("Valor inválido para kilómetros.");
                        }
                        break;
                    case 2:
                        Console.Write("Ingrese los grados Celsius: ");
                        if (double.TryParse(Console.ReadLine(), out double celsius))
                        {
                            double fahrenheit = (celsius * 9 / 5) + 32;
                            Console.WriteLine($"{celsius} grados Celsius son {fahrenheit} grados Fahrenheit.");
                        }
                        else
                        {
                            Console.WriteLine("Valor inválido para Celsius.");
                        }
                        break;
                    case 3:
                        Console.Write("Ingrese los kilogramos: ");
                        if (double.TryParse(Console.ReadLine(), out double kg))
                        {
                            double libras = kg * 2.20462;
                            Console.WriteLine($"{kg} kilogramos son {libras} libras.");
                        }
                        else
                        {
                            Console.WriteLine("Valor inválido para kilogramos.");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Por favor, seleccione una opción del menú.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Entrada no válida. Por favor, ingrese un número.");
            }
            Console.WriteLine();
        } while (opcion != 4);
    }
}