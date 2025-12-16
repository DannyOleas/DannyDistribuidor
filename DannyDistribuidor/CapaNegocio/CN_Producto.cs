using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DannyDistribuidor.CapaDatos;

namespace DannyDistribuidor.CapaNegocio
{
    public class CN_Producto
    {
        private CD_Producto objcd_producto = new CD_Producto();

        public List<Producto> Listar()
        {
            return objcd_producto.Listar();
        }

        public int Registrar(Producto obj, out string Mensaje)
        {
            Mensaje = string.Empty;

            if (obj.Codigo == "")
            {
                Mensaje = "Es necesario el codigo del producto";
                return 0;
            }

            if (obj.Nombre == "")
            {
                Mensaje = "Es necesario el nombre del producto";
                return 0;
            }

            if (obj.Descripcion == "")
            {
                Mensaje = "Es necesario la descripcion del producto";
                return 0;
            }

            return objcd_producto.Registrar(obj, out Mensaje);
        }

        public bool Editar(Producto obj, out string Mensaje)
        {
            Mensaje = string.Empty;

            if (obj.Codigo == "")
            {
                Mensaje = "Es necesario el codigo del producto";
                return false;
            }

            if (obj.Nombre == "")
            {
                Mensaje = "Es necesario el nombre del producto";
                return false;
            }

            if (obj.Descripcion == "")
            {
                Mensaje = "Es necesario la descripcion del producto";
                return false;
            }

            return objcd_producto.Editar(obj, out Mensaje);
        }

        public bool Eliminar(int id, out string Mensaje)
        {
            return objcd_producto.Eliminar(id, out Mensaje);
        }
    }
}