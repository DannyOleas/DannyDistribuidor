using System;

namespace DannyDistribuidor.CapaDatos
{
    public class Venta
    {
        public int IdVenta { get; set; }
        public Usuario oUsuario { get; set; } // Importante para saber quién vendió
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string DocumentoCliente { get; set; }
        public string NombreCliente { get; set; }
        public decimal MontoPago { get; set; }
        public decimal MontoCambio { get; set; }
        public decimal MontoTotal { get; set; }
        public string FechaRegistro { get; set; }
    }
}