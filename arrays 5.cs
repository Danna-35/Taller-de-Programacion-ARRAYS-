// Ejercicio 5 - Busqueda en un arreglo
using System;
class Program
{
    static void Main()
    {
        string[] productos = new string[5];
        string productoBuscado;

        for (int i = 0; i < productos.Length; i++)
        {
            Console.Write("Ingrese el nombre del producto {0}: ", i + 1);
            productos[i] = Console.ReadLine();
        }

        
        Console.Write("Ingrese el nombre del producto a buscar: ");
        productoBuscado = Console.ReadLine();

        
        if (Array.Exists(productos, element => element.Equals(productoBuscado, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("El producto '{0}' se encuentra en la lista.", productoBuscado);
        }
        else
        {
            Console.WriteLine("El producto '{0}' no se encuentra en la lista.", productoBuscado);
        }
    }
}
