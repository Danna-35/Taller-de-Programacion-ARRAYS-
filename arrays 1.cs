// Ejercico 1 - Registro de calificaciones:

using System;
class Program
{
    static void Main()
    {
        int[] calificaciones = new int[5];

        // Solicitar las calificaciones
        for (int i = 0; i < calificaciones.Length; i++)
        {
            Console.Write("Ingrese la calificación del estudiante " + (i + 1) + ": ");
            calificaciones[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Mostrar las calificaciones
        Console.WriteLine("Las calificaciones ingresadas son:");
        for (int i = 0; i < calificaciones.Length; i++)
        {
            Console.WriteLine("Estudiante " + (i + 1) + ": " + calificaciones[i]);
        }
    }
}

