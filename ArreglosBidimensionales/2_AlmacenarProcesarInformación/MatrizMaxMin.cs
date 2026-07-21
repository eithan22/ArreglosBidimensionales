using System;
using System.Collections.Generic;
using System.Text;

namespace ArreglosBidimensionales._2_AlmacenarProcesarInformación
{
    public class MatrizMaxMin
    {

        public void DeterminarMaxMin() 
        {

            Console.WriteLine("Ingrese el numero de filas");
            int filas = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingrese el numero de columnas");
            int columnas = Convert.ToInt32(Console.ReadLine());

            int[,] matriz = new int[filas, columnas];


            // Llenar la matriz
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.WriteLine($"Ingrese el valor para la posición [{i},{j}]:");
                    matriz[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }


            // MOSTRAR MATRIZ EN FORMA TABULAR 
            Console.WriteLine("\n--- Matriz ingresada ---");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($"{matriz[i, j],5}"); // ancho fijo de 5 para alinear columnas
                }
                Console.WriteLine();
            }

            // BUSCAR MAXIMO Y MINIMO CON SUS POSICIONES 
            int valorMax = matriz[0, 0];
            int filaMax = 0, colMax = 0;

            int valorMin = matriz[0, 0];
            int filaMin = 0, colMin = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    // Comparar y actualizar máximo
                    if (matriz[i, j] > valorMax)
                    {
                        valorMax = matriz[i, j];
                        filaMax = i;
                        colMax = j;
                    }
                    // Comparar y actualizar mínimo
                    if (matriz[i, j] < valorMin)
                    {
                        valorMin = matriz[i, j];
                        filaMin = i;
                        colMin = j;
                    }
                }
            }

            //MOSTRAR RESULTADOS
            Console.WriteLine("\n--- Resultados ---");
            Console.WriteLine($"Valor MAYOR: {valorMax}  ubicado en fila {filaMax}, columna {colMax}");
            Console.WriteLine($"Valor MENOR: {valorMin}  ubicado en fila {filaMin}, columna {colMin}");


        }
    }
}
