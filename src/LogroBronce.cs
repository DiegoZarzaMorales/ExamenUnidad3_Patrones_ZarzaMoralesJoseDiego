using System;

namespace SistemaHabitos
{
    public class LogroBronce : DecoradorHabito
    {
        private const int DiasRequeridos = 3;
        private bool logroDesbloqueado = false;

        public LogroBronce(IHabito habito) : base(habito) { }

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
                Console.WriteLine("  BRONCE");
            }
        }

        private void VerificarLogro()
        {
            if (!logroDesbloqueado && habitoBase.ObtenerDiasConsecutivos() >= DiasRequeridos)
            {
                logroDesbloqueado = true;
                Console.WriteLine("\n  LOGRO BRONCE!\n");
            }
        }
    }
}