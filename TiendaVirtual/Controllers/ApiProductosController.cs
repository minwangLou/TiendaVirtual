using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using TiendaVirtual.Models;

namespace TiendaVirtual.Controllers
{
    public class ApiProductosController : ApiController
    {
        private Model1Container db = new Model1Container();

        // Petición GET: api/ApiProductos
        [HttpGet]
        public IHttpActionResult ObtenerCatalogo()
        {
            // Transformamos los productos de la BD a un formato limpio y seguro
            var catalogo = db.Productos
                .Where(p => p.Activo)
                .Select(p => new
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Precio = p.Precio,
                    Stock = p.Cantidad,
                    Imagen = p.Imagen
                }).ToList();

            if (catalogo.Count == 0)
            {
                return NotFound(); // Error 404 si la tienda está vacía
            }

            return Ok(catalogo); // Código 200 OK y devuelve el JSON
        }

        // Siempre es buena práctica liberar la BD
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