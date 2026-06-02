// Escribe un programa que pida al usuario crear una contraseña. El programa debe validar en un bucle que la contraseña cumpla todas estas condiciones: mínimo 8 caracteres, al menos una letra mayúscula, al menos un número. Mientras no se cumplan todas las condiciones, el programa debe indicar exactamente cuál o cuáles requisitos faltan y volver a solicitarla. Cuando sea válida, mostrar "Contraseña aceptada"
using System;

class ValidarContrasena
{
    static void Main()
    {
        while (true) // Repite hasta que la contraseña sea válida
        {
            Console.Write("Ingrese una contraseña: ");
            string contrasena = Console.ReadLine();

            // Variables para verificar cada requisito
            bool tieneMayuscula = false;
            bool tieneNumero = false;
            bool longitudCorrecta = contrasena.Length >= 8;

            // Recorre cada carácter de la contraseña
            foreach (char c in contrasena)
            {
                // Verifica si existe al menos una letra mayúscula
                if (char.IsUpper(c))
                {
                    tieneMayuscula = true;
                }

                // Verifica si existe al menos un número
                if (char.IsDigit(c))
                {
                    tieneNumero = true;
                }
            }

            // Si cumple todos los requisitos, finaliza el programa
            if (longitudCorrecta && tieneMayuscula && tieneNumero)
            {
                Console.WriteLine("Contraseña aceptada");
                break;
            }

            // Informa exactamente qué requisitos faltan
            Console.WriteLine("La contraseña no cumple los siguientes requisitos:");

            if (!longitudCorrecta)
            {
                Console.WriteLine("- Debe tener al menos 8 caracteres.");
            }

            if (!tieneMayuscula)
            {
                Console.WriteLine("- Debe contener al menos una letra mayúscula.");
            }

            if (!tieneNumero)
            {
                Console.WriteLine("- Debe contener al menos un número.");
            }

            Console.WriteLine();
        }
    }
}