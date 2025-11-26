using System;

namespace ConsolaProyecto
{
    public static class Utils
    {
        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                if (int.TryParse(s, out int val)) return val;
                Console.WriteLine("Entrada inválida. Intenta de nuevo.");
            }
        }

        public static void PressEnterToContinue()
        {
            Console.WriteLine("Presione Enter para continuar...");
            Console.ReadLine();
        }
    }
}
