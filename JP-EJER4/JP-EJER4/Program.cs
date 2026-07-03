using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace JP_EJER4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Matriz: 2 turnos x 3 sesiones.
            int[,] asistencia = new int[2, 3];
            IngresarAsistencia(asistencia);
            Console.WriteLine("\nMATRIZ DE ASISTENCIA:");
            MostrarMatriz(asistencia);
            Console.WriteLine("\nREPORTE DE ASISTENCIA:");
            AnalizarAsistencia(asistencia);
            Console.WriteLine("\nPresione una tecla para finalizar...");
            Console.ReadKey();
        }
        static void IngresarAsistencia(int[,] asistencia)
        {
            for (int i = 0; i < asistencia.GetLength(0); i++)
            {
                Console.WriteLine($"\nTurno {i + 1} ");
                for (int j = 0; j < asistencia.GetLength(1); j++)
                {
                    Console.Write($"Asistentes en sesión {j + 1} : ");
                    // Completa la posición donde se guarda la asistencia.
                    asistencia[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }
        static void MostrarMatriz(int[,] asistencia)
        {
            for (int i = 0; i < asistencia.GetLength(0); i++)
            {
                for (int j = 0; j < asistencia.GetLength(1); j++)
                {
                    // Completa la posición que se debe mostrar.
                    Console.Write($" {asistencia[i, j],8} ");
                }
                Console.WriteLine();
            }
        }
        static void AnalizarAsistencia(int[,] asistencia)
        {
            // Promedio por sesión: se recorren columnas.
            for (int j = 0; j < asistencia.GetLength(1); j++)
            {
                int suma = 0;
                for (int i = 0; i < asistencia.GetLength(0); i++)
                {
                    // Completa la suma de asistentes de la sesión actual.
                    suma = suma + asistencia[i, j];
                }
                // Completa el divisor del promedio.
                double promedio = suma / (double)asistencia.GetLength(0);
                    Console.WriteLine($"Sesión {j + 1} : promedio {promedio:F2} ");
            }
            Console.WriteLine();
            // Menor asistencia por turno: se recorren filas.
            for (int i = 0; i < asistencia.GetLength(0); i++)
            {
                int menor = asistencia[i, 0];
                for (int j = 0; j < asistencia.GetLength(1); j++)
                {
                    // Completa la comparación y actualización del menor.
                    if (asistencia[i, j] < menor)
                    {
                        menor = asistencia[i, j];
                    }
                }
                Console.WriteLine($"Turno {i + 1} : menor asistencia {menor} ");
            }


        }
    }
}