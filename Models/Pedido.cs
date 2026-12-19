
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace PaginaDeCompra.Models
{
    public class Pedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [StringLength(128)]
        [Display(Name = "Usuario")]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser Usuario { get; set; }
        public double Importe { get; set; }
        [Required]
        [RegularExpression("^(Pendiente|Realizado)$")]
        [StringLength(30)]
        public string Estado { get; set; } = "Pendiente";

        [Required]
        public List<Producto> Productos { get; set; }
            = new List<Producto>();

        public DateTime? FechaPedido { get; set; }

        public void CalcularTotal()
        {
            if (Productos == null)
                Productos = new List<Producto>();

            Importe = Productos.Sum(p => p.Precio);
        }

        public Boolean AddProducto(Producto p, int cantidad)
        {
            if (Productos == null)
                Productos = new List<Producto>();

            if (p == null || cantidad <= 0)
                return false;

            if (p.Stock < cantidad)
                return false;

            for (int i = 0; i < cantidad; i++)
            {
                Productos.Add(p);
            }

            CalcularTotal();

            return true;
        }

        public Boolean DeleteProducto(int id)
        {
            if (Productos == null)
                return false;

            Producto producto = Productos.FirstOrDefault(p => p.Id == id);

            if (producto == null)
                return false;

            Productos.Remove(producto);

            CalcularTotal();

            return true;
        }
    }
}
