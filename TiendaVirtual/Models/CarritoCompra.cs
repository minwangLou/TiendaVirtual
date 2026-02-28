using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TiendaVirtual.Models
{
    public class CarritoCompra: List<Producto>
    {
        public List<Producto> productos {  get; set; }

        private List<ItemCarrito> coleccionLineas = new List<ItemCarrito>();

        //Añadir el producto
        public void AnadirItem(Producto producto, int cantidad)
        {
            ItemCarrito linea = coleccionLineas.FirstOrDefault(p => p.Producto.Id == producto.Id);

            if (linea == null)
            {
                coleccionLineas.Add(new ItemCarrito { Producto = producto, Cantidad = cantidad });
            }
            else
            {
                linea.Cantidad += cantidad;
            }
        }

        public void ActualizarItem(Producto producto, int cantidad)
        {
            ItemCarrito linea = coleccionLineas.FirstOrDefault(p => p.Producto.Id == producto.Id);
    
            if (linea != null)
            {
                linea.Cantidad = cantidad;
            }
        }


        // Eliminar producto
        public void EliminarItem(int productoId)
        {
            coleccionLineas.RemoveAll(l => l.Producto.Id == productoId);
        }

        // Calcular el total a pagar
        public decimal ObtenerTotal()
        {
            return coleccionLineas.Sum(e => e.Producto.Precio * e.Cantidad);
        }

        // Vaciar carrito
        public void Vaciar()
        {
            coleccionLineas.Clear();
        }

        // Devolver los elementos para visualizar en la vista
        public IEnumerable<ItemCarrito> Lineas
        {
            get { return coleccionLineas; }
        }
    }

}
