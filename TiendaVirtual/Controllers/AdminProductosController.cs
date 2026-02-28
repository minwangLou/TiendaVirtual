using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using TiendaVirtual.Models;
using TiendaVirtual.Filters;

namespace TiendaVirtual.Controllers
{
    [ValidarAdmin]
    public class AdminProductosController : Controller
    {
        private Model1Container db = new Model1Container();

        // GET: AdminProductos
        public ActionResult Index()
        {
            var catalogo = db.Productos
                .Where(p => p.Activo == true)
                .ToList();

            return View(catalogo);
        }

        // GET: AdminProductos/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Producto producto = db.Productos.Find(id);
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // GET: AdminProductos/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdminProductos/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Nombre,Cantidad,Precio,Imagen,Activo")] Producto producto, HttpPostedFileBase ficheroImagen)
        {
            if (ModelState.IsValid)
            {
                // Verifica si el usuario envió un archivo
                if (ficheroImagen != null && ficheroImagen.ContentLength > 0)
                {
                    //Sacar el nombre del archivo (ej: "mifoto.png")
                    string nombreArchivo = System.IO.Path.GetFileName(ficheroImagen.FileName);

                    // Decidir dónde guardarlo. 
                    // pasar ("~/Content/Images") en una ruta de disco real ("C:\Usuarios\TuProyecto\Content\Images")
                    string rutaFisica = Server.MapPath("~/Content/Images/" + nombreArchivo);

                    // Guarda la foto en el disco duro
                    ficheroImagen.SaveAs(rutaFisica);

                    // En la base de datos solo guarda el NOMBRE de foto
                    producto.Imagen = nombreArchivo;
                }

                actualizarStockAlert(producto);

                try
                {
                    // Activo esté en true por defecto
                    producto.Activo = true;

                    //Si no subió imagen, le ponemos una por defecto para que la BD no explote
                    if (string.IsNullOrEmpty(producto.Imagen))
                    {
                        producto.Imagen = "sin-foto.png"; // o el nombre que quieras
                    }

                    db.Productos.Add(producto);
                    db.SaveChanges();

                    return RedirectToAction("Index");
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    // imprimir en la ventana "Salida" de Visual Studio 
                    // qué campo está fallando y por qué.
                    foreach (var validationErrors in ex.EntityValidationErrors)
                    {
                        foreach (var validationError in validationErrors.ValidationErrors)
                        {
                            System.Diagnostics.Debug.WriteLine($"Propiedad: {validationError.PropertyName} Error: {validationError.ErrorMessage}");
                        }
                    }
                    ModelState.AddModelError("", "Error al guardar en la base de datos. Revisa los datos.");
                }

                return RedirectToAction("Index");
            }

            return View(producto);
        }

        // GET: AdminProductos/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Producto producto = db.Productos.Find(id);
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // POST: AdminProductos/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Nombre,Cantidad,Precio,Imagen,Activo")] Producto producto, HttpPostedFileBase ficheroImagen)
        {
            if (ModelState.IsValid)
            {
                // Comprobamos si el usuario ha seleccionado una imagen NUEVA
                if (ficheroImagen != null && ficheroImagen.ContentLength > 0)
                {
                    string nombreArchivo = System.IO.Path.GetFileName(ficheroImagen.FileName);
                    string rutaFisica = Server.MapPath("~/Content/Images/" + nombreArchivo);
                    ficheroImagen.SaveAs(rutaFisica);

                    // Actualizamos el producto con la nueva imagen
                    producto.Imagen = nombreArchivo;
                }
                // Si ficheroImagen es nulo, no hacemos nada con la imagen. 
                // El @Html.HiddenFor de la vista ya se encarga de enviarnos el nombre antiguo 
                // y se guardará tal cual en el objeto 'producto'.

                // Le decimos a Entity Framework que el producto ha sido modificado
                db.Entry(producto).State = System.Data.Entity.EntityState.Modified;

                actualizarStockAlert(producto);

                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(producto);
        }

        private void actualizarStockAlert(Producto producto)
        {
            if (producto.Cantidad >= 2)
            {
                // Buscamos si existe una alerta previa para este producto
                var alertaExistente = db.StockAlerts.FirstOrDefault(a => a.ProductoId == producto.Id);

                if (alertaExistente != null)
                {
                    // Si existe, la eliminamos de la base de datos
                    db.StockAlerts.Remove(alertaExistente);
                }
            }
            else
            {
                // (Opcional) Si edita a mano el stock y lo pone a menos de 2, 
                // comprobamos si ya hay alerta y si no la hay, la creamos.
                var alertaExistente = db.StockAlerts.FirstOrDefault(a => a.ProductoId == producto.Id);
                if (alertaExistente == null)
                {
                    db.StockAlerts.Add(new StockAlert { ProductoId = producto.Id, Fecha = System.DateTime.Now });
                }
            }
        }

        // GET: AdminProductos/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Producto producto = db.Productos.Find(id);
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // POST: AdminProductos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Producto producto = db.Productos.Find(id);
            producto.Activo = false;
            db.Entry(producto).State = System.Data.Entity.EntityState.Modified;
            db.SaveChanges();

            return RedirectToAction("Index");
        }


        public ActionResult AlertasStock()
        {
            // Buscamos todas las alertas. 
            // Usamos Include("Producto") para que nos traiga también el nombre del producto, no solo su ID.
            // Y las ordenamos por fecha (las más recientes primero).
            var alertas = db.StockAlerts.Include("Producto").OrderByDescending(a => a.Fecha).ToList();

            return View(alertas);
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
