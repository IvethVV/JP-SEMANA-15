using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jp_ejer1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creamos una matriz de 3 estudiantes por 3 criterios.
            int[,] notas = new int[3, 3];
            // Llamamos al método para ingresar datos.
            IngresarNotas(notas);
            Console.WriteLine("\nMATRIZ DE NOTAS:");
            // Llamamos al método para mostrar la matriz.
            MostrarMatriz(notas);
            Console.WriteLine("\nPROMEDIO POR ESTUDIANTE:");
            // Llamamos al método para calcular y mostrar promedios.
            MostrarPromediosPorEstudiante(notas);
        }
        static void IngresarNotas(int[,] matriz)
        {
            // Completa cómo obtener la cantidad de filas.
            int filas = matriz.GetLength(0);
            // Completa cómo obtener la cantidad de columnas.
            int columnas = matriz.GetLength(1);
            for (int i = 0; i < filas; i++)
            {
                Console.WriteLine($"\nEstudiante {i + 1} ");
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($"Ingrese nota del criterio {j + 1} : ");
                    // Completa la posición donde se guarda la nota.
                    matriz[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }
        static void MostrarMatriz(int[,] matriz)
        {
            int filas = matriz.GetLength(0);
            int columnas = matriz.GetLength(1);
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    // Completa la posición que se debe mostrar.
                    Console.Write(matriz[i, j] + "\t ");
                }
                Console.WriteLine();
            }
        }
        static void MostrarPromediosPorEstudiante(int[,] matriz)
        {
            int filas = matriz.GetLength(0);
            int columnas = matriz.GetLength(1);
            for (int i = 0; i < filas; i++)
            {
                // Completa el valor inicial del acumulador.
                int suma = 0;
                for (int j = 0; j < columnas; j++)
                {
                    // Completa la suma de las notas del estudiante.
                    suma = suma + matriz[i, j];
                }
                // Completa la fórmula del promedio.
                double promedio = suma / (double)columnas;
                Console.WriteLine($"Estudiante {i + 1} : {promedio:F2} ");
            }
        }
    }
}
