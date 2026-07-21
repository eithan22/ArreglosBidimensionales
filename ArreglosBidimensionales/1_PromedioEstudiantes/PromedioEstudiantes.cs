using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace ArreglosBidimensionales._1_PromedioEstudiantes
{
    public class PromedioEstudiantes
    {
        const int NUM_ESTUDIANTES = 4;
        const int NUM_MATERIAS = 3;

        string[] Estudiantes = new string[NUM_ESTUDIANTES];

        string[] Materias = { "Matemáticas", "Física", "Química" };

        double[,] Calificaciones = new double[NUM_ESTUDIANTES, NUM_MATERIAS];



        public void CalcularPromedio()
        {

            //llenar los campos
            for (int i = 0; i < NUM_ESTUDIANTES; i++)
            {
                Console.WriteLine($"Ingrese el nombre del estudiante {i+1}:");
                Estudiantes[i] = Console.ReadLine();

                for (int j = 0; j < NUM_MATERIAS; j++)
                {
                    Console.Write($"{Materias[j]}: ");
                    Calificaciones[i, j] = Convert.ToDouble(Console.ReadLine());

                }

            }

            Console.WriteLine("Promedios");

            PromedioEstudiante();

            Console.WriteLine();

            PromedioMateria();
            

        }


        // Calcular el promedio de cada estudiante
        //por fila

        private void PromedioEstudiante() {

            Console.WriteLine("Promedio del estudiante");

            for (int i = 0; i < NUM_ESTUDIANTES; i++)
            {
                double suma = 0;
                for (int j = 0; j < NUM_MATERIAS; j++)
                {
                    suma += Calificaciones[i, j];
                }
                double promedio = suma / NUM_MATERIAS;
                Console.WriteLine($"El promedio de {Estudiantes[i]} es: {promedio :F2}");

            }

        }

        private void PromedioMateria()
        {

            Console.WriteLine("Promedio por materia:");

            for (int j = 0; j < NUM_MATERIAS; j++)
            {
                double suma = 0;

                for (int i = 0; i < NUM_ESTUDIANTES; i++)
                {
                    suma += Calificaciones[i, j];

                }
                double promedio = suma / NUM_ESTUDIANTES;
                Console.WriteLine($"El promedio de {Materias[j]} es : {promedio :F2}");
            }

        }


         

    }

}
   
