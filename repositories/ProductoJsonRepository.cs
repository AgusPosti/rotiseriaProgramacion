using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Roticeria.repositories
{
    public class ProductoJsonRepository : IRepository<Producto>
    {
        private readonly string ruta;

        public ProductoJsonRepository()
        {
            ruta = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "datos",
                "productos.json"
            );
        }

        public List<Producto> LeerTodos()
        {
            // Si todavía no existe el archivo, devuelve una lista vacía.
            if (!File.Exists(ruta))
            {
                return new List<Producto>();
            }

            string json = File.ReadAllText(ruta);

            // Evita errores si el archivo está vacío.
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Producto>();
            }

            List<Producto> productos =
                JsonConvert.DeserializeObject<List<Producto>>(json);

            return productos ?? new List<Producto>();
        }

        public void GuardarTodos(List<Producto> items)
        {
            string carpeta = Path.GetDirectoryName(ruta);

            // Crea la carpeta datos si todavía no existe.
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
