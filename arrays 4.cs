// Ejercicio 4 - Inversion de un arreglo

using System;
class Program
{
    static void Main()
    {
        int[] numeros = new int[8];
        int i;

        // Leer los números
        for (i = 0; i < numeros.Length; i++)
        {
            Console.Write("Ingrese un número entero: ");
            numeros[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Invertir el arreglo
        Array.Reverse(numeros);

        // Mostrar el arreglo invertido
        Console.WriteLine("Arreglo invertido:");
        for (i = 0; i < numeros.Length; i++)
        {
            Console.WriteLine(numeros[i]);
        }
    }
}
