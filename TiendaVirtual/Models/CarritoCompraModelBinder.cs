using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TiendaVirtual.Models
{
    public class CarritoCompraModelBinder : IModelBinder
    {
        private const String sessionKey = "Carrito";


        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            //Intenta obtener el carrito de la sesión actual
            CarritoCompra carrito = (CarritoCompra)controllerContext.HttpContext.Session[sessionKey];

            // Si es nulo, crea uno nuevo
            if (carrito == null)
            {
                carrito = new CarritoCompra();

                // Lo guardamos en la sesión para las próximas veces
                if (controllerContext.HttpContext.Session != null)
                {
                    controllerContext.HttpContext.Session[sessionKey] = carrito;
                }
            }

            // 3. Devolvemos el carrito listo para usar
            return carrito;
        }

    }
}