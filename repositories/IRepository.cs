using Newtonsoft.Json;
using Proyecto_Roticeria.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Roticeria.repositories
{
    public interface IRepository<T>
        where T : class, IEntidad
    {
        List<T> LeerTodos();
        void GuardarTodos(List<T> items);
        T BuscarPorId(int id);
        void Agregar(T item);
        void Actualizar(T item);
        void Eliminar(int id);
    }
}
