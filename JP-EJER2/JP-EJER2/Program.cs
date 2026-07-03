using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JP_EJER2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creamos una matriz fija de 3 filas y 3 columnas.
            int[,] matriz = new int[3, 3];
            // Llamamos al método para ingresar valores.
            Ingresar(matriz);
            Console.WriteLine("\nMATRIZ ORIGINAL:");
            // Llamamos al método para imprimir la matriz original.
            Imprimir(matriz);
            // Llamamos al método que reemplaza la diagonal principal.
            ReemplazarDiagonal(matriz);
            Console.WriteLine("\nMATRIZ MODIFICADA:");
            // Llamamos al método para imprimir la matriz modificada.
            Imprimir(matriz);
        }
        static void Ingresar(int[,] m)
        {
            // Recorremos las filas.
            for (int i = 0; i < m.GetLength(0); i++)
            {
                // Recorremos las columnas.
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    Console.Write($"Posición [ {i + 1} , {j + 1} ]: ");
                    // Completa la posición donde se guarda el valor ingresado.
                    m[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }
        static void Imprimir(int[,] m)
        {
            // Recorremos las filas.
            for (int i = 0; i < m.GetLength(0); i++)
            {
                // Recorremos las columnas.
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    // Completa la posición que se debe mostrar.
                    Console.Write(m[i, j] + "\t ");
                }
                Console.WriteLine();
            }
        }
        static void ReemplazarDiagonal(int[,] m)
        {
            // Recorremos toda la matriz.
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    // Completa la condición para identificar la diagonal principal.
                    if (i == j)
                    {
                        // Completa la modificación de la diagonal.
                        m[i, j] = 0;
                    }


                }
            }
        }
    }
}
