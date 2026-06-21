using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Roticeria.repositories
{
    public class ClienteJsonRepository : IRepository<Cliente>
    {
        private readonly string ruta;

        public ClienteJsonRepository()
        {
            ruta = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "datos",
                "clientes.json"
            );
        }

        public List<Cliente> LeerTodos()
        {
            if (!File.Exists(ruta))
            {
                return new List<Cliente>();
            }

            string json = File.ReadAllText(ruta);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Cliente>();
            }

            return JsonConvert.DeserializeObject<List<Cliente>>(json)
                   ?? new List<Cliente>();
        }

        public void GuardarTodos(List<Cliente> items)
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
