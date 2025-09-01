//Ejercicio 2 - Promedio de edades 
using System;
class Program
{
    static void Main()
    {
        int[] edades = new int[10];
        int suma = 0;

        // Solicitar las edades
        for (int i = 0; i < edades.Length; i++)
        {
            Console.Write("Ingrese la edad de la persona " + (i + 1) + ": ");
            edades[i] = Convert.ToInt32(Console.ReadLine());
            suma += edades[i];
        }

        double promedio = (double)suma / edades.Length;
        Console.WriteLine("La edad promedio es: " + promedio);
    }
}
