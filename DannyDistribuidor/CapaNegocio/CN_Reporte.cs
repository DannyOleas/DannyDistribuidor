using System;
using System.Collections.Generic;
using DannyDistribuidor.CapaDatos;

namespace DannyDistribuidor.CapaNegocio
{
    public class CN_Reporte
    {
        private CD_Reporte objcd_reporte = new CD_Reporte();

        public List<ReporteVenta> Venta(string fechainicio, string fechafin, string idusuario)
        {
            return objcd_reporte.Venta(fechainicio, fechafin, idusuario);
        }
    }
}