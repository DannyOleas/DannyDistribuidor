namespace DannyDistribuidor.CapaDatos
{
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Descripcion { get; set; } = string.Empty; // <-- Inicializado para evitar warnings
        public bool Estado { get; set; }
        public string FechaRegistro { get; set; } = string.Empty;
    }
}