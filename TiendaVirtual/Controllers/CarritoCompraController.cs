using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TiendaVirtual.Models;

namespace TiendaVirtual.Controllers
{
    public class CarritoCompraController : Controller
    {
        //base de datos
        private Model1Container db = new Model1Container();

        // GET: CarritoCompra
        public ActionResult Index(CarritoCompra carritoCompra)
        {

        
            return View(carritoCompra);
        }

        /*
        public ActionResult AddToCart(int id, CarritoCompra cc)
        {
            cc.Add(container.Productos.Find(id));
            return RedirectToAction("Index");
        }
        */

        public ActionResult Agregar (CarritoCompra carrito, int productoId)
        {
            Producto producto = db.Productos.FirstOrDefault(p => p.Id == productoId);

            if (producto != null)
            {
                var lineaExistente = carrito.Lineas.FirstOrDefault(l => l.Producto.Id == productoId);
                int cantidadEnCarrito = lineaExistente != null ? lineaExistente.Cantidad : 0;


                if (cantidadEnCarrito < producto.Cantidad)
                {
                    carrito.AnadirItem(producto, 1);
                }
                else
                {
                    TempData["ErrorStock"] = "No puedes añadir más, solo quedan " + producto.Cantidad + " unidades de " + producto.Nombre;
                }
            }

            return RedirectToAction("Index");
        }

        public ActionResult Eliminar (CarritoCompra carrito, int productoId)
        {
            carrito.EliminarItem(productoId);

            return RedirectToAction("Index");
        }


        [HttpPost]
        public ActionResult ActualizarCantidad(CarritoCompra carrito, int productoId, int nuevaCantidad)
        {
            Producto producto = db.Productos.FirstOrDefault(p => p.Id == productoId);

            if (producto != null)
            {
                // Validamos que no pida más del stock disponible ni números negativos
                if (nuevaCantidad > 0 && nuevaCantidad <= producto.Cantidad)
                {
                    carrito.ActualizarItem(producto, nuevaCantidad);
                }else{
                    TempData["ErrorStock"] = "Error: El stock máximo de " + producto.Nombre + " es " + producto.Cantidad;
                }
            }

            return RedirectToAction("Index");
        }
    }
}