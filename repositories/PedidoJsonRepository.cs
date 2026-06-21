using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Roticeria.repositories
{
    public class PedidoJsonRepository : IRepository<Pedido>
    {
        private readonly string ruta;

        public PedidoJsonRepository()
        {
            ruta = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "datos",
                "pedidos.json"
            );
        }

        public List<Pedido> LeerTodos()
        {
            if (!File.Exists(ruta))
            {
                return new List<Pedido>();
            }

            string json = File.ReadAllText(ruta);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Pedido>();
            }

            List<Pedido> pedidos =
                JsonConvert.DeserializeObject<List<Pedido>>(json);

            return pedidos ?? new List<Pedido>();
        }

        public void GuardarTodos(List<Pedido> items)
        {
            string carpeta = Path.GetDirectoryName(ruta);

            if (!Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            string json = JsonConvert.SerializeObject(
                items,
                Formatting.Indented
            );

            File.WriteAllText(ruta, json);
        }
    }
}
