using System;

namespace ConsolaProyecto.Modules
{
    public static class IntegerOperations
    {
        public static void ShowMenu()
        {
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("===== SUBMENÚ ENTEROS =====");
                Console.WriteLine("1. Sumar");
                Console.WriteLine("2. Restar");
                Console.WriteLine("3. Multiplicar");
                Console.WriteLine("4. Dividir");
                Console.WriteLine("5. Otros");
                Console.WriteLine("6. Volver");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": Sumar(); break;
                    case "2": Restar(); break;
                    case "3": Multiplicar(); break;
                    case "4": Dividir(); break;
                    case "5": Otros(); break;
                    case "6": volver = true; break;
                    default:
                        Console.WriteLine("Opción inválida. Enter para continuar...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        // OPERACIONES
        static void Sumar()
        {
            Console.Clear();
            Console.WriteLine("=== SUMAR ===");
            int a = ReadInt("Ingrese el primer número: ");
            int b = ReadInt("Ingrese el segundo número: ");
            Console.WriteLine($"Resultado: {a + b}");
            Console.ReadLine();
        }

        static void Restar()
        {
            Console.Clear();
            Console.WriteLine("=== RESTAR ===");
            int a = ReadInt("Ingrese el primer número: ");
            int b = ReadInt("Ingrese el segundo número: ");
            Console.WriteLine($"Resultado: {a - b}");
            Console.ReadLine();
        }

        static void Multiplicar()
        {
            Console.Clear();
            Console.WriteLine("=== MULTIPLICAR ===");
            int a = ReadInt("Ingrese el primer número: ");
            int b = ReadInt("Ingrese el segundo número: ");
            Console.WriteLine($"Resultado: {a * b}");
            Console.ReadLine();
        }

        static void Dividir()
        {
            Console.Clear();
            Console.WriteLine("=== DIVIDIR ===");
            int a = ReadInt("Ingrese el primer número: ");
            int b;
            do
            {
                b = ReadInt("Ingrese el segundo número (≠0): ");
                if (b == 0)
                {
                    Console.WriteLine("Error: no se puede dividir entre 0.");
                }
            }
            while (b == 0);

            Console.WriteLine($"Resultado: {a / b}");
            Console.ReadLine();
        }

        static void Otros()
        {
            Console.Clear();
            Console.WriteLine("=== OTROS ===");
            Console.WriteLine("Operación: Potencia (a^b)");

            int a = ReadInt("Ingrese la base: ");
            int b = ReadInt("Ingrese el exponente: ");

            double result = Math.Pow(a, b);
            Console.WriteLine($"Resultado: {result}");
            Console.ReadLine();
        }

        // Lector seguro de enteros
        static int ReadInt(string msg)
        {
            int num;
            Console.Write(msg);
            while (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.Write("Entrada inválida. Intente de nuevo: ");
            }
            return num;
        }
    }
}
