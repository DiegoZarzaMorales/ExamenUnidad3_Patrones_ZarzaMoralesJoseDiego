using System;

namespace SistemaHabitos
{
    public class Habito : IHabito
    {
        private string nombre;
        private int diasConsecutivos;

        public Habito(string nombre)
        {
            this.nombre = nombre;
            this.diasConsecutivos = 0;
        }

        public string ObtenerNombre()
        {
            return nombre;
        }

        public void MarcarCompletado()
        {
            diasConsecutivos++;
            Console.WriteLine($"  Completado! ({diasConsecutivos} dias)");
        }

        public void MostrarProgreso()
        {
            Console.WriteLine($"Habito: {nombre}");
            Console.WriteLine($"  Dias consecutivos: {diasConsecutivos}");
        }

        public int ObtenerDiasConsecutivos()
        {
            return diasConsecutivos;
        }
    }
}