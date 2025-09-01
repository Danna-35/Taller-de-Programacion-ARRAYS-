// Ejercicio 3 - Numero mayor y menor.

using System;
class Program
{
    static void Main()
    {
        int[] numeros = new int[8];
        int mayor, menor;

        // Leer los números
        for (int i = 0; i < numeros.Length; i++)
        {
            Console.Write("Ingrese un número entero: ");
            numeros[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Determinar el número mayor y menor
        mayor = menor = numeros[0];
        for (int i = 1; i < numeros.Length; i++)
        {
            if (numeros[i] > mayor)
            {
                mayor = numeros[i];
            }
            if (numeros[i] < menor)
            {
                menor = numeros[i];
            }
        }

        // Mostrar los resultados
        Console.WriteLine("El número mayor es: " + mayor);
        Console.WriteLine("El número menor es: " + menor);
    }
}
