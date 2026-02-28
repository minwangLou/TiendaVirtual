using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using TiendaVirtual.Filters;
using TiendaVirtual.Models;

namespace TiendaVirtual.Controllers
{
    public class ProductosController : Controller
    {
        private Model1Container db = new Model1Container();

        // GET: Productos
        public ActionResult Index()
        {
            // Solo mostramos a los clientes los productos que NO han sido borrados
            var productosActivos = db.Productos.Where(p => p.Activo == true).ToList();
            return View(productosActivos);
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
