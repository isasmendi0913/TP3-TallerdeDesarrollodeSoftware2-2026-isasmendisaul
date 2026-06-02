using System;
using System.Globalization;

class CajasRegistradoras
{
    static void Main()
    {
        decimal subtotal = 0;
        decimal precio;
        int cantidadProductos = 0;

        CultureInfo cultura = new CultureInfo("es-AR");

        Console.WriteLine("Ingrese los precios de los productos (0 para finalizar):");

        while (true)
        {
            string input = Console.ReadLine();

            input = input.Replace('.', ',');

            if (decimal.TryParse(input, out precio)) // Validar que la entrada sea un número decimal
            {
                if (precio == 0)
                {
                    break;
                }

                subtotal += precio;
                cantidadProductos++;
                //
                Console.WriteLine($"{cantidadProductos}. {subtotal.ToString("C", cultura)}"
                );
            }
            else
            {
                Console.WriteLine("Entrada no válida. Ingrese un número.");
            }
        }

        decimal descuento = 0;
        decimal total = subtotal;
        //descuento
        if (subtotal > 5000)
        {
            descuento = subtotal * 0.10m;
            total = subtotal - descuento;
        }
        // Imprimir el ticket final
        Console.WriteLine("\n===== TICKET FINAL =====");
        Console.WriteLine($"Cantidad de productos: {cantidadProductos}");
        Console.WriteLine($"Subtotal: {subtotal.ToString("C", cultura)}");
        Console.WriteLine($"Descuento: {descuento.ToString("C", cultura)}");
        Console.WriteLine($"Total a pagar: {total.ToString("C", cultura)}");
    }
}