using System;

namespace SistemaHabitos
{
    public class LogroPlata : DecoradorHabito
    {
        private const int DiasRequeridos = 7;
        private bool logroDesbloqueado = false;

        public LogroPlata(IHabito habito) : base(habito) { }

        public override void MarcarCompletado()
        {
            base.MarcarCompletado();
            VerificarLogro();
        }

        public override void MostrarProgreso()
        {
            base.MostrarProgreso();
            if (logroDesbloqueado)
            {
                Console.WriteLine("  PLATA");
            }
        }

        private void VerificarLogro()
        {
            if (!logroDesbloqueado && habitoBase.ObtenerDiasConsecutivos() >= DiasRequeridos)
            {
                logroDesbloqueado = true;
                Console.WriteLine("\n  LOGRO PLATA!\n");
            }
        }
    }
}