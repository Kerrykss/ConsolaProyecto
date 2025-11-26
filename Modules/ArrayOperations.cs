using System;

namespace ConsolaProyecto.Modules
{
    public static class ArrayOperations
    {
        public static void ShowMenu()
        {
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("===== SUBMENÚ ARREGLOS =====");
                Console.WriteLine("1. Crear arreglo");
                Console.WriteLine("2. Ordenar arreglo");
                Console.WriteLine("3. Buscar en arreglo");
                Console.WriteLine("4. Unir arreglos");
                Console.WriteLine("5. Volver");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": Crear(); break;
                    case "2": Ordenar(); break;
                    case "3": Buscar(); break;
                    case "4": Unir(); break;
                    case "5": volver = true; break;
                    default:
                        Console.WriteLine("Opción inválida. Enter para continuar...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void Crear()
        {
            Console.Clear();
            Console.WriteLine("=== CREAR ARREGLO ===");

            int n = ReadInt("¿Cuántos elementos tendrá el arreglo?: ");
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
                arr[i] = ReadInt($"Elemento {i + 1}: ");

            Console.WriteLine("Arreglo creado:");
            PrintArray(arr);
            Console.ReadLine();
        }

        static void Ordenar()
        {
            Console.Clear();
            Console.WriteLine("=== ORDENAR ARREGLO ===");

            int n = ReadInt("Cantidad de elementos: ");
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
                arr[i] = ReadInt($"Elemento {i + 1}: ");

            Array.Sort(arr);

            Console.WriteLine("Arreglo ordenado:");
            PrintArray(arr);
            Console.ReadLine();
        }

        static void Buscar()
        {
            Console.Clear();
            Console.WriteLine("=== BUSCAR EN ARREGLO ===");

            int n = ReadInt("Cantidad de elementos: ");
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
                arr[i] = ReadInt($"Elemento {i + 1}: ");

            int target = ReadInt("Número a buscar: ");

            bool encontrado = Array.Exists(arr, x => x == target);

            Console.WriteLine(encontrado
                ? "El número SÍ está en el arreglo."
                : "El número NO está en el arreglo.");

            Console.ReadLine();
        }

        static void Unir()
        {
            Console.Clear();
            Console.WriteLine("=== UNIR ARREGLOS ===");

            Console.WriteLine("Primer arreglo:");
            int n1 = ReadInt("Tamaño: ");
            int[] a1 = new int[n1];

            for (int i = 0; i < n1; i++)
                a1[i] = ReadInt($"Elemento {i + 1}: ");

            Console.WriteLine("\nSegundo arreglo:");
            int n2 = ReadInt("Tamaño: ");
            int[] a2 = new int[n2];

            for (int i = 0; i < n2; i++)
                a2[i] = ReadInt($"Elemento {i + 1}: ");

            int[] unido = new int[n1 + n2];
            a1.CopyTo(unido, 0);
            a2.CopyTo(unido, n1);

            Console.WriteLine("\nArreglos unidos:");
            PrintArray(unido);
            Console.ReadLine();
        }

        // Métodos auxiliares
        static int ReadInt(string msg)
        {
            Console.Write(msg);
            int num;
            while (!int.TryParse(Console.ReadLine(), out num))
                Console.Write("Valor inválido. Intente de nuevo: ");
            return num;
        }

        static void PrintArray(int[] arr)
        {
            Console.WriteLine("[" + string.Join(", ", arr) + "]");
        }
    }
}
