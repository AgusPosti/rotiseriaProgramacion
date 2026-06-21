using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Roticeria.repositories
{
    public class EmpleadoJsonRepository : IRepository<Empleado>
    {
        private readonly string ruta;

        private readonly JsonSerializerSettings configuracion =
            new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto
            };

        public EmpleadoJsonRepository()
        {
            ruta = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "datos",
                "empleados.json"
            );
        }

        public List<Empleado> LeerTodos()
        {
            if (!File.Exists(ruta))
            {
                return new List<Empleado>();
            }

            string json = File.ReadAllText(ruta);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Empleado>();
            }

            List<Empleado> empleados =
                JsonConvert.DeserializeObject<List<Empleado>>(
                    json,
                    configuracion
                );

            return empleados ?? new List<Empleado>();
        }

        public void GuardarTodos(List<Empleado> items)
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
