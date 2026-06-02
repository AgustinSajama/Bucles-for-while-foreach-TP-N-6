using System;

class EjerciciosBucles
{
    static void Main()
    {
        // 1. Imprimir números del 1 al 20 con for
        Console.WriteLine("1. Números del 1 al 20:");
        for (int i = 1; i <= 20; i++)
            Console.Write(i + " ");
        Console.WriteLine("\n");

        // 2. Imprimir solo los pares del 2 al 20
        Console.WriteLine("2. Números pares del 2 al 20:");
        for (int i = 2; i <= 20; i += 2)
            Console.Write(i + " ");
        Console.WriteLine("\n");

        // 3. Calcular la suma de 1 a 100 con for
        int suma = 0;
        for (int i = 1; i <= 100; i++)
            suma += i;
        Console.WriteLine($"3. Suma del 1 al 100: {suma}\n");

        // 4. Cuenta regresiva del 10 al 1 con while
        Console.WriteLine("4. Cuenta regresiva:");
        int contador = 10;
        while (contador >= 1)
        {
            Console.Write(contador + " ");
            contador--;
        }
        Console.WriteLine("\n");

        // 5. Pedir al usuario un número hasta que ingrese uno positivo (do-while)
        int numero;
        do
        {
            Console.Write("5. Ingresa un número positivo: ");
            numero = int.Parse(Console.ReadLine()!);
        } while (numero <= 0);
        Console.WriteLine($"Número aceptado: {numero}\n");

        // 6. Imprimir tabla de multiplicar del 5
        Console.WriteLine("6. Tabla de multiplicar del 5:");
        for (int i = 1; i <= 10; i++)
            Console.WriteLine($"5 x {i} = {5 * i}");
        Console.WriteLine();

        // 7. Usar foreach para imprimir cada letra de un string
        string texto = "Hola Mundo";
        Console.WriteLine("7. Letras de 'Hola Mundo':");
        foreach (char letra in texto)
            Console.Write(letra + " ");
        Console.WriteLine("\n");

        // 8. Usar break para detener el bucle cuando se encuentra el número 13
        Console.WriteLine("8. Bucle del 1 al 20, se detiene en 13:");
        for (int i = 1; i <= 20; i++)
        {
            if (i == 13)
                break;
            Console.Write(i + " ");
        }
        Console.WriteLine("\n");

        // 9. Usar continue para saltar múltiplos de 3 (del 1 al 20)
        Console.WriteLine("9. Números del 1 al 20 saltando múltiplos de 3:");
        for (int i = 1; i <= 20; i++)
        {
            if (i % 3 == 0)
                continue;
            Console.Write(i + " ");
        }
        Console.WriteLine("\n");

        // 10. Patrón de asteriscos: 5 filas con bucles anidados
        Console.WriteLine("10. Patrón de asteriscos (5 filas):");
        for (int fila = 1; fila <= 5; fila++)
        {
            for (int col = 1; col <= fila; col++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }
}