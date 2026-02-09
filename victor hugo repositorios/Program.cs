using System;


class Program
{
    static void Main()
    {
        // Crear un generador de números aleatorios
        Random random = new Random();

        // Generar un número secreto entre 1 y 100
        int numeroSecreto = random.Next(1, 101);

        // decimos la cantidad máxima de intentos que puedes hacer
        int intentosMaximos = 7;

        // Contador para los intentos que hacemos
        int intentos = 0;

        // aviso para saber si el usuario adivinó el número
        bool adivino = false;


        Console.WriteLine("Adivina el número entre 1 y 100. Tienes 7 intentos.");


        // Ciclo que se ejecuta mientras el usuario tenga intentos y no haya adivinado
        while (intentos < intentosMaximos && !adivino)
        {
            // Pedir al usuario que ingrese su intento
            Console.Write($"Intento {intentos + 1}: Ingresa tu número: ");
            string entrada = Console.ReadLine();

            // Variable para almacenar el número ingresado
            int intentoUsuario;


            // Validar que la persona haya ingresado un número válido
            if (!int.TryParse(entrada, out intentoUsuario))
            {
                // Si no es un número válido, mostrar mensaje y pedir otro intento (no cuenta)
                Console.WriteLine("Por favor, ingresa un número válido.");
                continue; // Saltar al siguiente ciclo sin aumentar el contador de intentos
            }


            // Incrementar el contador de intentos válidos
            intentos++;


            // Comparar el número ingresado con el número secreto
            if (intentoUsuario == numeroSecreto)
            {
                adivino = true; // la persona adivinó correctamente
                Console.WriteLine($"¡Felicidades! Adivinaste el número en {intentos} intentos.");
            }
            else if (intentoUsuario < numeroSecreto)
            {
                // Dar pista si el número secreto es mayor
                Console.WriteLine("El número es mayor.");
            }
            else
            {
                // Dar pista si el número secreto es menor
                Console.WriteLine("El número es menor.");
            }
        }


        // Si terminó el ciclo y la persona no adivinó, mostrar mensaje de que no lo logro
        if (!adivino)
        {
            Console.WriteLine($"Lo siento, no lograste adivinar el número. Era: {numeroSecreto}");
        }
    }
}
