
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using PaginaDeCompra.Models;

namespace PaginaDeCompra.Controllers
{
    [Authorize]
    public class PedidosController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // AÑADIR PRODUCTO AL CARRO 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AñadirProductoAlCarro(int productoId, int cantidad = 1)
        {
            if (cantidad <= 0)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            string userId = User.Identity.GetUserId();

            Producto producto = db.Productos.Find(productoId);

            if (producto == null)
                return HttpNotFound();

            Pedido pedido = Session["Carro"] as Pedido;

            if (pedido == null || pedido.UserId != userId)
            {
                pedido = new Pedido
                {
                    UserId = userId
                };
            }

            bool añadido = pedido.AddProducto(producto, cantidad);

            if (!añadido)
            {
                return new HttpStatusCodeResult(
                    HttpStatusCode.BadRequest,
                    "No hay suficiente stock para añadir este producto."
                );
            }

            Session["Carro"] = pedido;

            return RedirectToAction("VerCarro");
        }


        // MOSTRAR PRODUCTOS DISPONIBLES
        public ActionResult AñadirProductoAlCarro()
        {
            var productos = db.Productos.ToList();

            return View(productos);
        }


        // VER CARRO
        public ActionResult VerCarro()
        {
            string userId = User.Identity.GetUserId();

            Pedido pedido = Session["Carro"] as Pedido;

            if (pedido == null || pedido.UserId != userId)
            {
                pedido = new Pedido
                {
                    UserId = userId
                };
            }

            pedido.CalcularTotal();

            Session["Carro"] = pedido;

            return View(pedido);
        }


        // CONFIRMAR PEDIDO (GET)
        public ActionResult ConfirmarPedido()
        {
            string userId = User.Identity.GetUserId();

            Pedido pedido = Session["Carro"] as Pedido;

            if (pedido == null ||
                pedido.UserId != userId ||
                pedido.Productos == null ||
                !pedido.Productos.Any())
            {
                return RedirectToAction("VerCarro");
            }

            pedido.CalcularTotal();

            return View(pedido);
        }


        // REALIZAR PEDIDO 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RealizarPedido(bool confirmar = false)
        {
            string userId = User.Identity.GetUserId();

            Pedido carrito = Session["Carro"] as Pedido;

            if (carrito == null ||
                carrito.UserId != userId ||
                carrito.Productos == null ||
                !carrito.Productos.Any())
            {
                return RedirectToAction("VerCarro");
            }

            if (!confirmar)
            {
                return RedirectToAction("ConfirmarPedido");
            }

            carrito.CalcularTotal();

            Pedido nuevoPedido = new Pedido
            {
                UserId = userId,
                FechaPedido = DateTime.Now,
                Estado = "Realizado",
                Importe = carrito.Importe
            };

            // Recuperar los productos desde la base de datos
            foreach (var grupo in carrito.Productos.GroupBy(p => p.Id))
            {
                Producto producto = db.Productos.Find(grupo.Key);

                if (producto == null)
                {
                    return HttpNotFound();
                }

                // Mantener una referencia por producto
                nuevoPedido.Productos.Add(producto);
            }

            // Guardar pedido
            db.Pedidos.Add(nuevoPedido);
            db.SaveChanges();

            // Vaciar carrito después de guardar
            Session["Carro"] = null;

            return RedirectToAction(
                "DetallesDelPedido",
                new { id = nuevoPedido.Id }
            );
        }


        // MOSTRAR PEDIDOS DEL USUARIO
        public ActionResult MisPedido()
        {
            string userId = User.Identity.GetUserId();

            var pedidos = db.Pedidos
                .Include(p => p.Productos)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.FechaPedido)
                .ToList();

            return View(pedidos);
        }


        // ELIMINAR PRODUCTO DEL CARRO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarDelCarro(int productoId)
        {
            string userId = User.Identity.GetUserId();

            Pedido pedido = Session["Carro"] as Pedido;

            if (pedido != null && pedido.UserId == userId)
            {
                pedido.DeleteProducto(productoId);
                Session["Carro"] = pedido;
            }

            return RedirectToAction("VerCarro");
        }


        // DETALLES DEL PEDIDO
        public ActionResult DetallesDelPedido(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            string userId = User.Identity.GetUserId();

            // Buscar el pedido comprobando también su propietario
            Pedido pedido = db.Pedidos
                .Include(p => p.Productos)
                .FirstOrDefault(p =>
                    p.Id == id &&
                    p.UserId == userId
                );

            if (pedido == null)
            {
                return HttpNotFound();
            }

            return View(pedido);
        }


        // LIBERAR RECURSOS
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
