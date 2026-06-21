using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Roticeria.repositories
{
    public class DespachoJsonRepository : IRepository<Despacho>
    {
        private readonly string ruta;

        private readonly JsonSerializerSettings configuracion =
            new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto
            };

        public DespachoJsonRepository()
        {
            ruta = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "datos",
                "despachos.json"
            );
        }

        public List<Despacho> LeerTodos()
        {
            if (!File.Exists(ruta))
            {
                return new List<Despacho>();
            }

            string json = File.ReadAllText(ruta);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Despacho>();
            }

            List<Despacho> despachos =
                JsonConvert.DeserializeObject<List<Despacho>>(
                    json,
                    configuracion
                );

            return despachos ?? new List<Despacho>();
        }

        public void GuardarTodos(List<Despacho> items)
        {
            string carpeta = Path.GetDirectoryName(ruta);

            if (!Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            string json = JsonConvert.SerializeObject(
                items,
                Formatting.Indented,
                configuracion
            );

            File.WriteAllText(ruta, json);
        }
    }
}
