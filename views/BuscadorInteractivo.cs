using System;
using System.Collections.Generic;

namespace Proyecto_Roticeria.views
{
	/// <summary>
	/// Permite buscar en tiempo real sobre una lista mientras el usuario escribe.
	/// Muestra coincidencias actualizadas con cada tecla.
	/// Devuelve el texto ingresado al presionar Enter (o null si se canceló con Escape).
	/// </summary>
	public static class BuscadorInteractivo
	{
		/// <summary>
		/// Muestra un buscador interactivo que filtra la lista mientras se escribe.
		/// </summary>
		/// <typeparam name="T">Tipo de elemento a buscar.</typeparam>
		/// <param name="titulo">Título del encabezado.</param>
		/// <param name="labelBusqueda">Texto del campo de búsqueda (ej: "Buscar cliente:").</param>
		/// <param name="lista">Lista completa de elementos.</param>
		/// <param name="obtenerTexto">Función que convierte un elemento en su texto de visualización.</param>
		/// <param name="filtro">Función que decide si un elemento coincide con el texto escrito.</param>
		/// <param name="maxResultados">Máximo de resultados a mostrar simultáneamente.</param>
		/// <returns>El texto ingresado, o null si se canceló con Escape.</returns>
		public static string Buscar<T>(
			string titulo,
			string labelBusqueda,
			List<T> lista,
			Func<T, string> obtenerTexto,
			Func<T, string, bool> filtro,
			int maxResultados = 8)
		{
			Console.Clear();
			EstilosConsola.MostrarEncabezado(titulo);

			Console.ForegroundColor = ConsoleColor.DarkGray;
			Console.WriteLine("  Escribí para buscar | Enter para confirmar | Escape para cancelar");
			Console.ResetColor();
			Console.WriteLine();

			string query = "";
			int filaCursor = Console.CursorTop; // fila donde está el input

			while (true)
			{
				// -- Redibujar el input --
				Console.SetCursorPosition(0, filaCursor);
				Console.ForegroundColor = ConsoleColor.Yellow;
				Console.Write($"  {labelBusqueda} ");
				Console.ResetColor();
				Console.Write(query);
				// Limpiar el resto de la línea por si se borró un carácter
				Console.Write(new string(' ', Math.Max(0, Console.WindowWidth - Console.CursorLeft - 1)));

				// -- Calcular coincidencias --
				List<T> coincidencias = new List<T>();
				if (!string.IsNullOrEmpty(query))
				{
					foreach (T item in lista)
					{
						if (filtro(item, query))
						{
							coincidencias.Add(item);
						}
					}
				}

				// -- Redibujar resultados --
				int filaResultados = filaCursor + 2;
				Console.SetCursorPosition(0, filaResultados);

				if (string.IsNullOrEmpty(query))
				{
					Console.ForegroundColor = ConsoleColor.DarkGray;
					Console.WriteLine("  Empezá a escribir para ver resultados...");
					Console.ResetColor();
					LimpiarLineasExtra(filaResultados + 1, maxResultados + 2);
				}
				else if (coincidencias.Count == 0)
				{
					Console.ForegroundColor = ConsoleColor.Red;
					Console.WriteLine($"  No se encontraron resultados para \"{query}\".");
					Console.ResetColor();
					LimpiarLineasExtra(filaResultados + 1, maxResultados + 2);
				}
				else
				{
					int mostrar = Math.Min(coincidencias.Count, maxResultados);

					Console.ForegroundColor = ConsoleColor.DarkGray;
					Console.WriteLine($"  {coincidencias.Count} resultado(s) encontrado(s):");
					Console.ResetColor();

					for (int i = 0; i < mostrar; i++)
					{
						Console.ForegroundColor = ConsoleColor.Cyan;
						Console.Write("  ? ");
						Console.ResetColor();
						// Truncar si es muy largo para que no rompa la línea
						string texto = obtenerTexto(coincidencias[i]);
						if (texto.Length > Console.WindowWidth - 6)
							texto = texto.Substring(0, Console.WindowWidth - 9) + "...";
						Console.WriteLine(texto);
					}

					if (coincidencias.Count > maxResultados)
					{
						Console.ForegroundColor = ConsoleColor.DarkGray;
						Console.WriteLine($"  ... y {coincidencias.Count - maxResultados} más. Seguí escribiendo para filtrar.");
						Console.ResetColor();
					}

					// Limpiar líneas sobrantes de búsquedas anteriores
					LimpiarLineasExtra(filaResultados + 1 + mostrar + (coincidencias.Count > maxResultados ? 1 : 0), maxResultados + 2);
				}

				// Volver el cursor al final del input para que el usuario lo vea
				int posInput = $"  {labelBusqueda} ".Length + query.Length;
				Console.SetCursorPosition(Math.Min(posInput, Console.WindowWidth - 1), filaCursor);

				// -- Leer tecla --
				ConsoleKeyInfo tecla = Console.ReadKey(intercept: true);

				if (tecla.Key == ConsoleKey.Enter)
				{
					Console.WriteLine();
					return query;
				}
				else if (tecla.Key == ConsoleKey.Escape)
				{
					Console.WriteLine();
					return null;
				}
				else if (tecla.Key == ConsoleKey.Backspace)
				{
					if (query.Length > 0)
						query = query.Substring(0, query.Length - 1);
				}
				else if (!char.IsControl(tecla.KeyChar))
				{
					query += tecla.KeyChar;
				}
			}
		}

		// Limpia N líneas a partir de una fila para evitar basura visual de búsquedas anteriores
		private static void LimpiarLineasExtra(int filaInicio, int cantidad)
		{
			for (int i = 0; i < cantidad; i++)
			{
				int fila = filaInicio + i;
				if (fila >= Console.BufferHeight) break;
				Console.SetCursorPosition(0, fila);
				Console.Write(new string(' ', Console.WindowWidth - 1));
			}
		}
	}
}