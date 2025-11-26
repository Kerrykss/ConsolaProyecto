using System;
using ConsolaProyecto.Modules;

namespace ConsolaProyecto
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Consola - Proyecto Final";

            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("===== CONSOLA =====");
                Console.WriteLine("1. Enteros");
                Console.WriteLine("2. Strings");
                Console.WriteLine("3. Arreglos");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        IntegerOperations.ShowMenu();
                        break;

                    case "2":
                        StringOperations.ShowMenu();
                        break;

                    case "3":
                        ArrayOperations.ShowMenu();
                        break;

                    case "4":
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("Opción inválida. Presione Enter para continuar...");
                        Console.ReadLine();
                        break;
                }
            }

            Console.WriteLine("Saliendo... Presione Enter para cerrar.");
            Console.ReadLine();
        }
    }
}
