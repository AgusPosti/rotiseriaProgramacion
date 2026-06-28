using Proyecto_Roticeria.repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Roticeria.controllers
{
    public class PedidoController
    {
        private List<Pedido> pedidos;
        private IRepository<Pedido> repositorio;

        public PedidoController()
        {
            //pedidos = new List<Pedido>();
            repositorio = new JsonRepository<Pedido>("datos/pedidos.json");
            pedidos = repositorio.LeerTodos();
        }

        private void Recargar()
        {
            pedidos = repositorio.LeerTodos();
        }

        public bool CrearPedido(string cliente, string despacho)
        {
            if (!ValidarDatosPedido(cliente, despacho))
            {
                return false;
            }

            Pedido pedido = new Pedido(cliente, despacho);

            //pedidos.Add(pedido);
            //repositorio.GuardarTodos(pedidos);
            repositorio.Agregar(pedido);
            Recargar();
            return true;
        }

        public List<Pedido> ObtenerPedidos()
        {
            return pedidos;
        }

        public Pedido BuscarPedidoPorId(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            return repositorio.BuscarPorId(id);
        }

        public bool AgregarProductoAPedido(int idPedido, Producto producto)
        {
            Pedido pedido = BuscarPedidoPorId(idPedido);

            if (pedido == null)
            {
                return false;
            }

            if (producto == null)
            {
                return false;
            }

            if (!producto.EsValido())
            {
                return false;
            }

            pedido.AgregarProducto(producto);
            repositorio.Actualizar(pedido);
            Recargar();
            //repositorio.GuardarTodos(pedidos);
            return true;
        }

        public bool EliminarProductoDelPedido(int idPedido, Producto producto)
        {
            Pedido pedido = BuscarPedidoPorId(idPedido);

            if (pedido == null)
            {
                return false;
            }

            if (producto == null)
            {
                return false;
            }

            bool eliminado = pedido.EliminarProducto(producto);
            
            if (eliminado)
            {
                //repositorio.GuardarTodos(pedidos);
                repositorio.Actualizar(pedido);
                Recargar();
            }

            return eliminado;
        }

        public double CalcularTotalPedido(int idPedido)
        {
            Pedido pedido = BuscarPedidoPorId(idPedido);

            if (pedido == null)
            {
                return 0;
            }

            return pedido.CalcularTotal();
        }

        public bool ActualizarDespachoPedido(int idPedido, string nuevoEstado)
        {
            Pedido pedido = BuscarPedidoPorId(idPedido);

            if (pedido == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(nuevoEstado))
            {
                return false;
            }

            pedido.ActualizarDespacho(nuevoEstado);
            repositorio.Actualizar(pedido);
            Recargar();
            //repositorio.GuardarTodos(pedidos);
            return true;
        }

        public bool PedidoEstaDespachado(int idPedido)
        {
            Pedido pedido = BuscarPedidoPorId(idPedido);

            if (pedido == null)
            {
                return false;
            }

            return pedido.EstaDespachado();
        }

        public bool EliminarPedido(int idPedido)
        {
            Pedido pedido = BuscarPedidoPorId(idPedido);

            if (pedido == null)
            {
                return false;
            }

            //pedidos.Remove(pedido);
            //repositorio.GuardarTodos(pedidos);
            repositorio.Eliminar(pedido.Id);
            Recargar();
            return true;
        }

        public string ObtenerResumenPedido(int idPedido)
        {
            Pedido pedido = BuscarPedidoPorId(idPedido);

            if (pedido == null)
            {
                return "Pedido no encontrado.";
            }

            return pedido.ToString();
        }

        public double CalcularTotalDeTodosLosPedidos()
        {
            double total = 0;

            foreach (Pedido pedido in pedidos)
            {
                total += pedido.CalcularTotal();
            }

            return total;
        }

        //validaciones

        private bool ValidarDatosPedido(string cliente, string despacho)
        {
            if (string.IsNullOrWhiteSpace(cliente))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(despacho))
            {
                return false;
            }

            return true;
        }
    }
}
