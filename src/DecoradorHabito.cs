namespace SistemaHabitos
{
    public abstract class DecoradorHabito : IHabito
    {
        protected IHabito habitoBase;

        public DecoradorHabito(IHabito habito)
        {
            this.habitoBase = habito;
        }

        public virtual string ObtenerNombre()
        {
            return habitoBase.ObtenerNombre();
        }

        public virtual void MarcarCompletado()
        {
            habitoBase.MarcarCompletado();
        }

        public virtual void MostrarProgreso()
        {
            habitoBase.MostrarProgreso();
        }

        public virtual int ObtenerDiasConsecutivos()
        {
            return habitoBase.ObtenerDiasConsecutivos();
        }
    }
}
 