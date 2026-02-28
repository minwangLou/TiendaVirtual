using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TiendaVirtual.Models
{
    // 1. Vinculamos la clase auto-generada con nuestras reglas
    [MetadataType(typeof(ProductoMetadata))]
    public partial class Producto
    {

    }

    // las reglas de variables
    public class ProductoMetadata
    {
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Debes indicar una cantidad inicial.")]
        [Range(0, 10000, ErrorMessage = "La cantidad debe estar entre 0 y 10.000 unidades.")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, 99999.99, ErrorMessage = "El precio debe ser mayor a 0.")]
        public decimal Precio { get; set; }

        // Si la imagen no es obligatoria al crear, no le pones [Required]
        public string Imagen { get; set; }
    }
}