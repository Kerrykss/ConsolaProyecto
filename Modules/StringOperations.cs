using System;

namespace ConsolaProyecto.Modules
{
    public static class StringOperations
    {
        public static void ShowMenu()
        {
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("===== SUBMENÚ STRINGS =====");
                Console.WriteLine("1. Concatenar");
                Console.WriteLine("2. Buscar palabra");
                Console.WriteLine("3. Formato");
                Console.WriteLine("4. Volver");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": Concatenar(); break;
                    case "2": Buscar(); break;
                    case "3": Formato(); break;
                    case "4": volver = true; break;
                    default:
                        Console.WriteLine("Opción inválida. Enter para continuar...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void Concatenar()
        {
            Console.Clear();
            Console.WriteLine("=== CONCATENAR ===");
            Console.Write("Ingrese primer texto: ");
            string a = Console.ReadLine();
            Console.Write("Ingrese segundo texto: ");
            string b = Console.ReadLine();

            Console.WriteLine($"Resultado: {a + " " + b}");
            Console.ReadLine();
        }

        static void Buscar()
        {
            Console.Clear();
            Console.WriteLine("=== BUSCAR PALABRA ===");
            Console.Write("Ingrese texto: ");
            string texto = Console.ReadLine();
            Console.Write("Ingrese palabra a buscar: ");
            string palabra = Console.ReadLine();

            if (texto.Contains(palabra))
                Console.WriteLine("La palabra SÍ se encuentra.");
            else
                Console.WriteLine("La palabra NO se encuentra.");

            Console.ReadLine();
        }

        static void Formato()
        {
            Console.Clear();
            Console.WriteLine("=== FORMATO ===");
            Console.Write("Ingrese texto: ");
            string t = Console.ReadLine();

            Console.WriteLine("Mayúsculas: " + t.ToUpper());
            Console.WriteLine("Minúsculas: " + t.ToLower());
            Console.WriteLine("Longitud: " + t.Length);

            Console.ReadLine();
        }
    }
}
