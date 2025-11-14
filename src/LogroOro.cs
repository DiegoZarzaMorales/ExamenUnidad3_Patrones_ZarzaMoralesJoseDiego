using System;

namespace SistemaHabitos
{
    public class LogroOro : DecoradorHabito
    {
        private const int DiasRequeridos = 21;
        private bool logroDesbloqueado = false;

        public LogroOro(IHabito habito) : base(habito) { }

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
                Console.WriteLine("  ORO - Ahora si es un Habito!");
            }
        }

        private void VerificarLogro()
        {
            if (!logroDesbloqueado && habitoBase.ObtenerDiasConsecutivos() >= DiasRequeridos)
            {
                logroDesbloqueado = true;
                Console.WriteLine("\n  LOGRO ORO - Ahora si es un Habito!\n");
            }
        }
    }
}