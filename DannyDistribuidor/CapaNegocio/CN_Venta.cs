using System;
using System.Collections.Generic;
using System.Data;
using DannyDistribuidor.CapaDatos;

namespace DannyDistribuidor.CapaNegocio
{
    // ¡OJO! Aquí debe decir "CN_Venta", NO "Venta"
    public class CN_Venta
    {
        private CD_Venta objcd_venta = new CD_Venta();

        public int ObtenerCorrelativo()
        {
            return objcd_venta.ObtenerCorrelativo();
        }

        public bool Registrar(Venta obj, DataTable DetalleVenta, out string Mensaje, out int IdVentaGenerada)
        {
            IdVentaGenerada = objcd_venta.Registrar(obj, DetalleVenta, out Mensaje);
            return IdVentaGenerada != 0;
        }
    }
}