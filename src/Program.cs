using System;

namespace SistemaHabitos
{
    class Program
    {
        static void Main(string[] args)
        {
            FachadaSistema sistema = new FachadaSistema();
            bool continuar = true;

            MostrarBienvenida();

            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        sistema.MarcarHabitosDelDia();
                        break;
                    case "2":
                        sistema.MostrarResumen();
                        break;
                    case "3":
                        Console.Write("Nombre del nuevo habito: ");
                        string nombreHabito = Console.ReadLine();
                        sistema.AgregarHabito(nombreHabito);
                        Console.WriteLine("Habito agregado!");
                        break;
                    case "4":
                        continuar = false;
                        MostrarDespedida();
                        break;
                    default:
                        Console.WriteLine("Opcion no valida. Intenta de nuevo.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void MostrarBienvenida()
        {
            Console.Clear();
            Console.WriteLine("============================");
            Console.WriteLine("   SISTEMA DE HABITOS");
            Console.WriteLine("============================\n");
        }

        static void MostrarMenu()
        {
            Console.WriteLine("\nMENU:");
            Console.WriteLine("1. Marcar habito");
            Console.WriteLine("2. Ver resumen");
            Console.WriteLine("3. Agregar nuevo habito");
            Console.WriteLine("4. Salir");
            Console.Write("\nOpcion: ");
        }

        static void MostrarDespedida()
        {
            Console.WriteLine("\nGracias!\n");
        }
    }
}