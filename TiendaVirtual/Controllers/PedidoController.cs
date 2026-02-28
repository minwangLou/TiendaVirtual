using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TiendaVirtual.Models;

namespace TiendaVirtual.Controllers
{
    [Authorize]
    public class PedidoController : Controller
    {
        private Model1Container db = new Model1Container();

        // GET: Pedido
        public ActionResult Index()
        {
            string correoAdmin = ConfigurationManager.AppSettings["AdminEmail"];
            List<Pedido> misPedidos;

            // Si el usuario actual es el Administrador, le traemos TODOS los pedidos
            if (User.Identity.Name == correoAdmin)
            {
                misPedidos = db.Pedidos.OrderByDescending(p => p.Fecha).ToList();
                ViewBag.EsAdmin = true; // Guardamos esto para la vista
            }
            // Si es un cliente normal, le traemos SOLO LOS SUYOS
            else
            {
                misPedidos = db.Pedidos.Where(p => p.CorreoUsuario == User.Identity.Name)
                                       .OrderByDescending(p => p.Fecha).ToList();
                ViewBag.EsAdmin = false;
            }

            return View(misPedidos);
        }


        // Acción que se ejecuta al pulsar "Finalizar Pedido" en el carrito
        public ActionResult Checkout(CarritoCompra carrito)
        {
            // 1. Validar que el carrito no esté vacío
            if (!carrito.Lineas.Any())
            {
                return RedirectToAction("Index", "Carrito"); // Si está vacío, le devolvemos al carrito
            }

            // 2. Crear el objeto Pedido principal (Cabecera)
            Pedido nuevoPedido = new Pedido
            {
                Fecha = DateTime.Now,
                // Si el usuario hizo login, guardamos su nombre. Si no, "Cliente Anónimo"
                CorreoUsuario = User.Identity.IsAuthenticated ? User.Identity.Name : "Cliente Anónimo",
                PrecioTotal = carrito.ObtenerTotal()
            };

            db.Pedidos.Add(nuevoPedido); // Lo preparamos para guardar

            // 3. Recorrer el carrito para crear los Detalles y restar el Stock
            foreach (var linea in carrito.Lineas)
            {
                // A. Crear el detalle del pedido (la línea de la factura)
                PedidoDetalle detalle = new PedidoDetalle
                {
                    Pedido = nuevoPedido, // Entity Framework es listo y conectará los IDs automáticamente
                    ProductoId = linea.Producto.Id,
                    Cantidad = linea.Cantidad,
                    PrecioUnitario = linea.Producto.Precio
                };
                db.PedidoDetalles.Add(detalle);

                // B. REQUISITO OBLIGATORIO: Disminuir del stock
                // Buscamos el producto real en la BD para actualizarlo
                Producto productoDB = db.Productos.Find(linea.Producto.Id);
                if (productoDB != null)
                {
                    productoDB.Cantidad -= linea.Cantidad;

                    // C. REQUISITO OPCIONAL: Generar alerta si el stock baja de 2
                    if (productoDB.Cantidad < 2)
                    {
                        StockAlert alerta = new StockAlert
                        {
                            ProductoId = productoDB.Id,
                            Fecha = DateTime.Now
                        };
                        db.StockAlerts.Add(alerta);
                    }
                }
            }

            // 4. Guardar TODO en la base de datos de golpe (Transacción segura)
            db.SaveChanges();

            // 5. Vaciar el carrito en memoria porque la compra ya se ha realizado
            carrito.Vaciar();

            // 6. Redirigir a una pantalla de agradecimiento
            return View("Completado", nuevoPedido);
        }



        // DETALLE DE UN PEDIDO ESPECÍFICO
        [Authorize]
        public ActionResult Details(int id)
        {
            // Buscamos el pedido en la BD
            Pedido pedido = db.Pedidos.Find(id);

            if (pedido == null)
            {
                return HttpNotFound();
            }

            // Compro que el cliente no intente cotillear el pedido de otro
            string correoAdmin = ConfigurationManager.AppSettings["AdminEmail"];
            if (pedido.CorreoUsuario != User.Identity.Name && User.Identity.Name != correoAdmin)
            {
                // Si no es el dueño ni el admin, le damos error de acceso denegado
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.Forbidden, "No tienes permiso para ver este pedido.");
            }

            return View(pedido);
        }

    }



}