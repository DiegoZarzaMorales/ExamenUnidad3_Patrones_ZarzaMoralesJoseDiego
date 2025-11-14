namespace SistemaHabitos
{
    public interface IHabito
    {
        string ObtenerNombre();
        void MarcarCompletado();
        void MostrarProgreso();
        int ObtenerDiasConsecutivos();
    }
}
