
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaginaDeCompra.Models
{
    public class Producto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio. Introduce un nombre descriptivo para el recurso HW.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres. Acórtalo e inténtalo de nuevo.")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria. Explica brevemente en qué consiste.")]
        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, 100000, ErrorMessage = "El precio debe estar entre 0.01 y 100000.")]
        [Display(Name = "Precio")]
        public double Precio { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio.")]
        [Range(0, 10000, ErrorMessage = "El stock debe estar entre 0 y 10000.")]
        [Display(Name = "Stock")]
        public int Stock { get; set; }

    }
}
