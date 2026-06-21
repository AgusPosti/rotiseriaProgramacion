using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Roticeria.repositories
{
    public interface IRepository<T>
    {
        List<T> LeerTodos();
        void GuardarTodos(List<T> items);
    }
}
