
using ArreglosBidimensionales._1_PromedioEstudiantes;
using ArreglosBidimensionales._2_AlmacenarProcesarInformación;

class Program
{

    static void Main(string[] args)
    {
     
        while (true)
        
        {
            Console.WriteLine("Menu");
            Console.WriteLine("1 - Promedio de Calificaciones");
            Console.WriteLine("2 - Almacenar y procesar información");
            Console.WriteLine("3 - Salir");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    new PromedioEstudiantes().CalcularPromedio();
                    break;
                case "2":
                    new MatrizMaxMin().DeterminarMaxMin();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Opción no válida");
                    break;
            }
        }




    }


}