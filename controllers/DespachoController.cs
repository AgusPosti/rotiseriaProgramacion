using Newtonsoft.Json;
using Proyecto_Roticeria.repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Roticeria.controllers
{
    public class DespachoController
    {
        private List<Despacho> despachos;
        private IRepository<Despacho> repositorio;

        public DespachoController()
        {
            JsonSerializerSettings configuracionDespachos = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                TypeNameHandling = TypeNameHandling.Auto
            };

            repositorio = new JsonRepository<Despacho>(
                "datos/despachos.json",
                configuracionDespachos
            );

            despachos = repositorio.LeerTodos();
        }

        private void Recargar()
        {
            despachos = repositorio.LeerTodos();
        }

        public bool CrearDelivery(TimeSpan hora, double costo, string direccion)
        {
            if (!ValidarDatosDespacho(hora, costo))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(direccion))
            {
                return false;
            }

            Delivery delivery = new Delivery(hora, costo, direccion);

            //despachos.Add(delivery);
            //repositorio.GuardarTodos(despachos);
            repositorio.Agregar(delivery);
            Recargar();
            return true;
        }

        public bool CrearRetiro(TimeSpan hora, double costo, string TipoDespacho)
        {
            if (!ValidarDatosDespacho(hora, costo))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(TipoDespacho))
            {
                return false;
            }

            Retiro retiro = new Retiro(hora, costo, TipoDespacho);

            //despachos.Add(retiro);
            //repositorio.GuardarTodos(despachos);
            repositorio.Agregar(retiro);
            Recargar();
            return true;
        }

        public List<Despacho> ObtenerDespacho()
        {
            return despachos;
        }

        public Despacho BuscarDespachoPorId(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            return repositorio.BuscarPorId(id);
        }

        public bool EliminarDespacho(int idDespacho)
        {
            Despacho despacho = BuscarDespachoPorId(idDespacho);
            
            if (despacho == null)
            {
                return false;
            }

            //despachos.Remove(despacho);
            //repositorio.GuardarTodos(despachos);
            repositorio.Eliminar(despacho.Id);
            Recargar();
            return true;
        }

        public List<Delivery> ObtenerDeliveries()
        {
            List<Delivery> deliveries = new List<Delivery>();

            foreach (Despacho despacho in despachos)
            {
                if (despacho is Delivery)
                {
                    deliveries.Add((Delivery)despacho);
                }
            }

            return deliveries;
        }

        public List<Retiro> ObtenerRetiros()
        {
            List<Retiro> retiros = new List<Retiro>();

            foreach (Despacho despacho in despachos)
            {
                if (despacho is Retiro)
                {
                    retiros.Add((Retiro)despacho);
                }
            }

            return retiros;
        }

       /*public bool AsignarDeliveryAPedido(Pedido pedido)
        {
            if (pedido == null)
            {
                return false;
            }

            pedido.ActualizarDespacho("Delivery");
            return true;
        }

        public bool AsignarRetiroAPedido(Pedido pedido)
        {
            if (pedido == null)
            {
                return false;
            }

            pedido.ActualizarDespacho("Retiro en local");
            return true;
        }

        public bool MarcarPedidoComoDespachado(Pedido pedido)
        {
            if (pedido == null)
            {
                return false;
            }

            pedido.ActualizarDespacho("Despachado");
            return true;
        }

        public bool MarcarPedidoComoPendiente(Pedido pedido)
        {
            if (pedido == null)
            {
                return false;
            }

            pedido.ActualizarDespacho("Pendiente");
            return true;
        }*/

        //validaciones
        private bool ValidarDatosDespacho(TimeSpan hora, double costo)
        {
            if (hora < TimeSpan.Zero)
            {
                return false;
            }

            if (costo < 0)
            {
                return false;
            }

            return true;
        }
    }
}
