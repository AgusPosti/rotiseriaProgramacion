using Proyecto_Roticeria.controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Roticeria.views
{
    public class ProductoView
    {
        private ProductoController productoController;

        public ProductoView(ProductoController productoController)
        {
            this.productoController = productoController;
        }

        public void MostrarMenuProductos()
        {
            int opcion;

            do
            {
                string[] opciones =
                {
                "1. Agregar producto",
                "2. Listar productos",
                "3. Buscar producto",
                "4. Eliminar producto",
                "5. Cambiar precio",
                "6. Mostrar producto más barato",
                "7. Mostrar producto más caro",
                "8. Ordenar productos por precio",
                "9. Calcular total de productos",
                "0. Volver"
                };

                opcion = EstilosConsola.MostrarMenu("MENÚ PRODUCTOS", opciones);

                switch (opcion)
                {
                    case 1:
                        AgregarProducto();
                        break;

                    case 2:
                        ListarProductos();
                        break;

                    case 3:
                        BuscarProducto();
                        break;

                    case 4:
                        EliminarProducto();
                        break;

                    case 5:
                        CambiarPrecio();
                        break;

                    case 6:
                        MostrarProductoMasBarato();
                        break;

                    case 7:
                        MostrarProductoMasCaro();
                        break;

                    case 8:
                        OrdenarProductosPorPrecio();
                        break;

                    case 9:
                        CalcularTotalProductos();
                        break;

                    case 0:
                        Console.WriteLine("Volviendo al menú principal...");
                        break;

                    default:
                        EstilosConsola.MostrarError("Opción inválida.");
                        break;
                }

            } while (opcion != 0);
        }

        private void AgregarProducto()
        {
            EstilosConsola.MostrarEncabezado("AGREGAR PRODUCTO");

            string nombre = LeerTexto("Nombre del producto: ");
            double precio = LeerDouble("Precio: ");

            bool agregado = productoController.AgregarProducto(nombre, precio);

            if (agregado)
            {
                EstilosConsola.MostrarExito("Producto agregado correctamente.");
            }
            else
            {
                EstilosConsola.MostrarError("No se pudo agregar el producto. Verifique los datos o revise si el producto ya existe.");
            }
        }

        private void ListarProductos()
        {
            EstilosConsola.MostrarEncabezado("LISTA DE PRODUCTOS");

            List<Producto> productos = productoController.ObtenerProductos();

            if (productos.Count == 0)
            {
                EstilosConsola.MostrarError("No hay productos cargados.");
                return;
            }

            foreach (Producto producto in productos)
            {
                MostrarDatosProducto(producto);
            }

            EstilosConsola.Pausar();
        }

        private void BuscarProducto()
        {
            List<Producto> todosLosProductos = productoController.ObtenerProductos();

            if (todosLosProductos.Count == 0)
            {
                EstilosConsola.MostrarEncabezado("BUSCAR PRODUCTO");
                EstilosConsola.MostrarError("No hay productos cargados.");
                return;
            }

            // Búsqueda interactiva tecla por tecla
            string texto = BuscadorInteractivo.Buscar(
                titulo: "BUSCAR PRODUCTO",
                labelBusqueda: "Nombre del producto:",
                lista: todosLosProductos,
                obtenerTexto: p => $"{p.Nombre} | ${p.Precio:F2}",
                filtro: (p, q) => p.Nombre.ToLower().Contains(q.ToLower())
            );

            // El usuario canceló con Escape
            if (texto == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(texto))
            {
                EstilosConsola.MostrarError("No ingresaste ningún texto para buscar.");
                return;
            }

            List<Producto> encontrados = productoController.BuscarProductosPorNombre(texto);

            Console.Clear();
            EstilosConsola.MostrarEncabezado("RESULTADOS DE BÚSQUEDA");

            if (encontrados.Count == 0)
            {
                EstilosConsola.MostrarError($"No se encontraron productos para \"{texto}\".");
                return;
            }

            foreach (Producto producto in encontrados)
            {
                MostrarDatosProducto(producto);
            }

            EstilosConsola.Pausar();
        }

        private void EliminarProducto()
        {
            List<Producto> todosLosProductos = productoController.ObtenerProductos();

            if (todosLosProductos.Count == 0)
            {
                EstilosConsola.MostrarEncabezado("ELIMINAR PRODUCTO");
                EstilosConsola.MostrarError("No hay productos cargados.");
                return;
            }

            // Búsqueda interactiva para seleccionar el producto a eliminar
            string texto = BuscadorInteractivo.Buscar(
                titulo: "ELIMINAR PRODUCTO",
                labelBusqueda: "Buscar producto a eliminar:",
                lista: todosLosProductos,
                obtenerTexto: p => $"{p.Nombre} | ${p.Precio:F2}",
                filtro: (p, q) => p.Nombre.ToLower().Contains(q.ToLower())
            );

            if (texto == null || string.IsNullOrWhiteSpace(texto))
            {
                return;
            }

            // Si hay exactamente un resultado, confirmar y eliminar
            List<Producto> encontrados = productoController.BuscarProductosPorNombre(texto);

            Console.Clear();
            EstilosConsola.MostrarEncabezado("ELIMINAR PRODUCTO");

            if (encontrados.Count == 0)
            {
                EstilosConsola.MostrarError($"No se encontró ningún producto para \"{texto}\".");
                return;
            }

            // Mostrar los productos encontrados y pedir confirmación del nombre exacto
            Console.WriteLine("Producto(s) encontrado(s):");
            foreach (Producto p in encontrados)
            {
                MostrarDatosProducto(p);
            }

            string nombreExacto = LeerTexto("Ingrese el nombre exacto del producto a eliminar: ");

            bool eliminado = productoController.EliminarProducto(nombreExacto);

            if (eliminado)
            {
                EstilosConsola.MostrarExito("Producto eliminado correctamente.");
            }
            else
            {
                EstilosConsola.MostrarError("No se encontró un producto con ese nombre exacto.");
            }
        }

        private void CambiarPrecio()
        {
            List<Producto> todosLosProductos = productoController.ObtenerProductos();

            if (todosLosProductos.Count == 0)
            {
                EstilosConsola.MostrarEncabezado("CAMBIAR PRECIO");
                EstilosConsola.MostrarError("No hay productos cargados.");
                return;
            }

            // Búsqueda interactiva para seleccionar el producto
            string texto = BuscadorInteractivo.Buscar(
                titulo: "CAMBIAR PRECIO",
                labelBusqueda: "Buscar producto:",
                lista: todosLosProductos,
                obtenerTexto: p => $"{p.Nombre} | ${p.Precio:F2}",
                filtro: (p, q) => p.Nombre.ToLower().Contains(q.ToLower())
            );

            if (texto == null || string.IsNullOrWhiteSpace(texto))
            {
                return;
            }

            Console.Clear();
            EstilosConsola.MostrarEncabezado("CAMBIAR PRECIO");

            Producto producto = productoController.BuscarProductoPorNombre(texto);

            if (producto == null)
            {
                // Puede que haya escrito parte del nombre; mostrar coincidencias
                List<Producto> encontrados = productoController.BuscarProductosPorNombre(texto);

                if (encontrados.Count == 0)
                {
                    EstilosConsola.MostrarError($"No se encontró ningún producto para \"{texto}\".");
                    return;
                }

                Console.WriteLine("Producto(s) encontrado(s):");
                foreach (Producto p in encontrados)
                {
                    MostrarDatosProducto(p);
                }

                string nombreExacto = LeerTexto("Ingrese el nombre exacto del producto: ");
                producto = productoController.BuscarProductoPorNombre(nombreExacto);

                if (producto == null)
                {
                    EstilosConsola.MostrarError("No se encontró un producto con ese nombre exacto.");
                    return;
                }
            }

            Console.WriteLine("Producto seleccionado:");
            MostrarDatosProducto(producto);

            Console.WriteLine("Seleccione el tipo de cambio:");
            Console.WriteLine("1. Aplicar descuento");
            Console.WriteLine("2. Aumentar precio");
            Console.WriteLine("0. Cancelar");

            int opcion = LeerEntero("Opción: ");

            if (opcion == 0)
            {
                Console.WriteLine("Operación cancelada.");
                EstilosConsola.Pausar();
                return;
            }

            double porcentaje = LeerDouble("Ingrese porcentaje: ");
            bool resultado = false;

            switch (opcion)
            {
                case 1:
                    resultado = productoController.AplicarDescuento(producto.Nombre, porcentaje);
                    if (resultado)
                        EstilosConsola.MostrarExito("Descuento aplicado correctamente.");
                    else
                        EstilosConsola.MostrarError("No se pudo aplicar el descuento. Verifique el porcentaje.");
                    break;

                case 2:
                    resultado = productoController.AumentarPrecio(producto.Nombre, porcentaje);
                    if (resultado)
                        EstilosConsola.MostrarExito("Precio aumentado correctamente.");
                    else
                        EstilosConsola.MostrarError("No se pudo aumentar el precio. Verifique el porcentaje.");
                    break;

                default:
                    EstilosConsola.MostrarError("Opción inválida.");
                    break;
            }
        }

        private void MostrarProductoMasBarato()
        {
            EstilosConsola.MostrarEncabezado("PRODUCTO MÁS BARATO");

            Producto producto = productoController.ObtenerProductoMasBarato();

            if (producto == null)
                EstilosConsola.MostrarError("No hay productos cargados.");
            else
            {
                MostrarDatosProducto(producto);
                EstilosConsola.Pausar();
            }
        }

        private void MostrarProductoMasCaro()
        {
            EstilosConsola.MostrarEncabezado("PRODUCTO MÁS CARO");

            Producto producto = productoController.ObtenerProductoMasCaro();

            if (producto == null)
                EstilosConsola.MostrarError("No hay productos cargados.");
            else
            {
                MostrarDatosProducto(producto);
                EstilosConsola.Pausar();
            }
        }

        private void OrdenarProductosPorPrecio()
        {
            EstilosConsola.MostrarEncabezado("PRODUCTOS ORDENADOS POR PRECIO");

            List<Producto> productosOrdenados = productoController.OrdenarPorPrecioAscendente();

            if (productosOrdenados.Count == 0)
            {
                EstilosConsola.MostrarError("No hay productos cargados.");
                return;
            }

            foreach (Producto producto in productosOrdenados)
            {
                MostrarDatosProducto(producto);
            }

            EstilosConsola.Pausar();
        }

        private void CalcularTotalProductos()
        {
            EstilosConsola.MostrarEncabezado("TOTAL DE PRODUCTOS");

            double total = productoController.CalcularTotalProductos();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"La suma de precios de todos los productos es: ${total}");
            Console.ResetColor();

            EstilosConsola.Pausar();
        }

        private void MostrarDatosProducto(Producto producto)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("------------------------------");
            Console.ResetColor();

            Console.WriteLine($"ID: {producto.Id}");
            Console.WriteLine(producto.ToString());

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("------------------------------");
            Console.ResetColor();
        }

        private string LeerTexto(string mensaje)
        {
            string texto;

            do
            {
                Console.Write(mensaje);
                texto = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(texto))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("El dato no puede estar vacío.");
                    Console.ResetColor();
                }

            } while (string.IsNullOrWhiteSpace(texto));

            return texto;
        }

        private double LeerDouble(string mensaje)
        {
            double numero;

            Console.Write(mensaje);

            while (!double.TryParse(Console.ReadLine(), out numero))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Dato inválido. Ingrese un número válido.");
                Console.ResetColor();

                Console.Write(mensaje);
            }

            return numero;
        }

        private int LeerEntero(string mensaje)
        {
            int numero;

            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                EstilosConsola.MostrarError("Dato inválido. Ingrese solo números.", false);
                Console.Write(mensaje);
            }

            return numero;
        }
    }

