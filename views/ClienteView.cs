using Proyecto_Roticeria.controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Roticeria.views
{
    public class ClienteView
    {
        private ClienteController clienteController;

        public ClienteView(ClienteController clienteController)
        {
            this.clienteController = clienteController;
        }

        public void MostrarMenuClientes()
        {
            int opcion;

            do
            {
                string[] opciones =
                {
                "1. Agregar cliente",
                "2. Listar clientes",
                "3. Buscar cliente por DNI",
                "4. Buscar cliente",
                "5. Eliminar cliente",
                "0. Volver"
                };

                opcion = EstilosConsola.MostrarMenu("MENÚ CLIENTES", opciones);

                switch (opcion)
                {
                    case 1:
                        AgregarCliente();
                        break;

                    case 2:
                        ListarClientes();
                        break;

                    case 3:
                        BuscarClientePorDni();
                        break;

                    case 4:
                        BuscarCliente();
                        break;

                    case 5:
                        EliminarCliente();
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

        private void AgregarCliente()
        {
            EstilosConsola.MostrarEncabezado("AGREGAR CLIENTE");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            string apellido = Console.ReadLine();

            int dni = LeerEntero("DNI: ");

            Console.Write("Dirección: ");
            string direccion = Console.ReadLine();

            int telefono = LeerEntero("Teléfono: ");

            bool agregado = clienteController.AgregarCliente(nombre, apellido, dni, direccion, telefono);

            if (agregado)
            {
                EstilosConsola.MostrarExito("Cliente agregado correctamente.");
            }
            else
            {
                EstilosConsola.MostrarError("No se pudo agregar el cliente. Verifique los datos o revise si el DNI ya existe.");
            }
        }

        private void ListarClientes()
        {
            EstilosConsola.MostrarEncabezado("LISTA DE CLIENTES");

            List<Cliente> clientes = clienteController.ObtenerClientes();

            if (clientes.Count == 0)
            {
                EstilosConsola.MostrarError("No hay clientes cargados.");
                return;
            }

            foreach (Cliente cliente in clientes)
            {
                MostrarDatosCliente(cliente);
            }

            EstilosConsola.Pausar();
        }

        private void BuscarClientePorDni()
        {
            EstilosConsola.MostrarEncabezado("BUSCAR CLIENTE POR DNI");

            int dni = LeerEntero("Ingrese DNI: ");

            Cliente cliente = clienteController.BuscarClientePorDni(dni);

            if (cliente == null)
            {
                EstilosConsola.MostrarError("No se encontró un cliente con ese DNI.");
            }
            else
            {
                MostrarDatosCliente(cliente);
                EstilosConsola.Pausar();
            }
        }

        private void BuscarCliente()
        {
            List<Cliente> todosLosClientes = clienteController.ObtenerClientes();

            if (todosLosClientes.Count == 0)
            {
                EstilosConsola.MostrarEncabezado("BUSCAR CLIENTE");
                EstilosConsola.MostrarError("No hay clientes cargados.");
                return;
            }

            // Búsqueda interactiva tecla por tecla
            string texto = BuscadorInteractivo.Buscar(
                titulo: "BUSCAR CLIENTE",
                labelBusqueda: "Nombre o apellido:",
                lista: todosLosClientes,
                obtenerTexto: c => $"{c.Nombre} {c.Apellido} | DNI: {c.Dni} | {c.Direccion}",
                filtro: (c, q) =>
                    c.Nombre.ToLower().Contains(q.ToLower()) ||
                    c.Apellido.ToLower().Contains(q.ToLower())
            );

            // El usuario canceló con Escape
            if (texto == null)
            {
                return;
            }

            // Mostrar resultados finales
            if (string.IsNullOrWhiteSpace(texto))
            {
                EstilosConsola.MostrarError("No ingresaste ningún texto para buscar.");
                return;
            }

            List<Cliente> encontrados = clienteController.BuscarCliente(texto);

            Console.Clear();
            EstilosConsola.MostrarEncabezado("RESULTADOS DE BÚSQUEDA");

            if (encontrados.Count == 0)
            {
                EstilosConsola.MostrarError($"No se encontraron clientes para \"{texto}\".");
                return;
            }

            foreach (Cliente cliente in encontrados)
            {
                MostrarDatosCliente(cliente);
            }

            EstilosConsola.Pausar();
        }

        private void EliminarCliente()
        {
            EstilosConsola.MostrarEncabezado("ELIMINAR CLIENTE");

            int dni = LeerEntero("Ingrese DNI del cliente a eliminar: ");

            bool eliminado = clienteController.EliminarCliente(dni);

            if (eliminado)
            {
                EstilosConsola.MostrarExito("Cliente eliminado correctamente.");
            }
            else
            {
                EstilosConsola.MostrarError("No se encontró un cliente con ese DNI.");
            }
        }

        private void MostrarDatosCliente(Cliente cliente)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("------------------------------");
            Console.ResetColor();

            Console.WriteLine($"ID: {cliente.Id}");
            Console.WriteLine(cliente.ToString());

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("------------------------------");
            Console.ResetColor();
        }

        private int LeerEntero(string mensaje)
        {
            int numero;

            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                EstilosConsola.MostrarError("Dato inválido. Ingrese solo números.");
                Console.Write(mensaje);
            }

            return numero;
        }
    }


