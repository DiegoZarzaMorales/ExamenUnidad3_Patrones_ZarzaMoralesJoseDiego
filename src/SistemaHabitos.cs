using System;
using System.Collections.Generic;

namespace SistemaHabitos
{
    public class FachadaSistema
    {
        private List<IHabito> habitos;

        public FachadaSistema()
        {
            habitos = new List<IHabito>();
            CargarHabitosPredeterminados();
        }

        private void CargarHabitosPredeterminados()
        {
            AgregarHabito("Leer 30 minutos");
            AgregarHabito("Hacer ejercicio");
            AgregarHabito("Estudiar 1 hora");
            AgregarHabito("Beber 8 vasos de agua");
            AgregarHabito("Dormir 8 horas");
        }

        public void AgregarHabito(string nombreHabito)
        {
            IHabito habito = new Habito(nombreHabito);
            habito = new LogroBronce(habito);
            habito = new LogroPlata(habito);
            habito = new LogroOro(habito);
            habitos.Add(habito);
        }

        public void MarcarHabitosDelDia()
        {
            bool continuarMarcando = true;

            while (continuarMarcando)
            {
                MostrarListaHabitos();
                Console.Write("\nSelecciona un habito (1-{0}) o '0' para salir: ", habitos.Count);
                string entrada = Console.ReadLine();

                if (entrada == "0")
                {
                    continuarMarcando = false;
                }
                else if (int.TryParse(entrada, out int indice) && indice > 0 && indice <= habitos.Count)
                {
                    Console.WriteLine();
                    habitos[indice - 1].MarcarCompletado();
                    Console.WriteLine("\nPresiona Enter para continuar...");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("\nOpcion invalida. Intenta de nuevo.");
                    Console.ReadKey();
                }
            }
        }

        private void MostrarListaHabitos()
        {
            Console.Clear();
            Console.WriteLine("\nHABITOS:\n");

            for (int i = 0; i < habitos.Count; i++)
            {
                int dias = habitos[i].ObtenerDiasConsecutivos();
                Console.WriteLine($"{i + 1}. {habitos[i].ObtenerNombre()} ({dias})");
            }

            Console.WriteLine();
        }

        public void MostrarResumen()
        {
            Console.WriteLine("\nRESUMEN:\n");

            foreach (var habito in habitos)
            {
                habito.MostrarProgreso();
                Console.WriteLine();
            }
        }
    }
}