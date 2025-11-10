
using System;
using System.Linq;
using Gestion_Envio.Models;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAlmacen
{
    public class Programa
    {
        static void Main(string[] args)
        {
            using var contexto = new TP2Context();
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=== GESTIÓN DE ALMACENES ===");
                Console.WriteLine("1. Listar almacenes");
                Console.WriteLine("2. Agregar almacén");
                Console.WriteLine("3. Modificar almacén");
                Console.WriteLine("4. Eliminar almacén");
                Console.WriteLine("5. Salir");
                Console.Write("Elija una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        ListarAlmacenes(contexto);
                        break;
                    case "2":
                        AgregarAlmacen(contexto);
                        break;
                    case "3":
                        ModificarAlmacen(contexto);
                        break;
                    case "4":
                        EliminarAlmacen(contexto);
                        break;
                    case "5":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ListarAlmacenes(TP2Context contexto)
        {
            Console.Clear();
            Console.WriteLine("=== LISTA DE ALMACENES ===");

            var lista = contexto.Almacens.ToList();

            if (lista.Count == 0)
            {
                Console.WriteLine("No hay almacenes registrados.");
            }
            else
            {
                foreach (var a in lista)
                {
                    Console.WriteLine($"\nID: {a.AlmacenId}");
                    Console.WriteLine($"Nombre: {a.Nombre}");
                    Console.WriteLine($"Dirección: {a.Direccion}");
                    Console.WriteLine($"Capacidad Peso: {a.CapacidadPeso}");
                    Console.WriteLine($"Capacidad Volumen: {a.CapacidadVolumen}");
                    Console.WriteLine($"Temperatura: {a.Temperatura}");
                    Console.WriteLine($"Humedad: {a.Humedad}");
                    Console.WriteLine($"Fecha Registro: {a.FechaRegistro}");
                    Console.WriteLine("-----------------------------------");
                }
            }

            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }

        static void AgregarAlmacen(TP2Context contexto)
        {
            Console.Clear();
            Console.WriteLine("=== AGREGAR NUEVO ALMACÉN ===");

            Console.Write("Ingrese el nombre del almacén: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese la dirección: ");
            string direccion = Console.ReadLine();

            Console.Write("Ingrese la capacidad de peso (kg): ");
            decimal? capacidadPeso = LeerDecimal();

            Console.Write("Ingrese la capacidad de volumen (m³): ");
            decimal? capacidadVolumen = LeerDecimal();

            Console.Write("Ingrese la temperatura (°C): ");
            decimal? temperatura = LeerDecimal();

            Console.Write("Ingrese la humedad (%): ");
            decimal? humedad = LeerDecimal();

            var nuevo = new Almacen
            {
                Nombre = nombre,
                Direccion = direccion,
                CapacidadPeso = capacidadPeso,
                CapacidadVolumen = capacidadVolumen,
                Temperatura = temperatura,
                Humedad = humedad,
                FechaRegistro = DateOnly.FromDateTime(DateTime.Now)
            };

            contexto.Almacens.Add(nuevo);
            contexto.SaveChanges();

            Console.WriteLine("\nAlmacén agregado correctamente. Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void ModificarAlmacen(TP2Context contexto)
        {
            Console.Clear();
            Console.WriteLine("=== MODIFICAR ALMACÉN ===");

            Console.Write("Ingrese el ID del almacén que desea modificar: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var almacen = contexto.Almacens.Find(id);

                if (almacen != null)
                {
                    Console.WriteLine("\nPresione ENTER si desea mantener el valor actual.\n");

                    Console.Write($"Nuevo nombre (actual: {almacen.Nombre}): ");
                    string nuevoNombre = Console.ReadLine();
                    if (!string.IsNullOrEmpty(nuevoNombre))
                        almacen.Nombre = nuevoNombre;

                    Console.Write($"Nueva dirección (actual: {almacen.Direccion}): ");
                    string nuevaDireccion = Console.ReadLine();
                    if (!string.IsNullOrEmpty(nuevaDireccion))
                        almacen.Direccion = nuevaDireccion;

                    Console.Write($"Nueva capacidad de peso (actual: {almacen.CapacidadPeso}): ");
                    string pesoInput = Console.ReadLine();
                    if (decimal.TryParse(pesoInput, out decimal nuevoPeso))
                        almacen.CapacidadPeso = nuevoPeso;

                    Console.Write($"Nueva capacidad de volumen (actual: {almacen.CapacidadVolumen}): ");
                    string volInput = Console.ReadLine();
                    if (decimal.TryParse(volInput, out decimal nuevoVol))
                        almacen.CapacidadVolumen = nuevoVol;

                    Console.Write($"Nueva temperatura (actual: {almacen.Temperatura}): ");
                    string tempInput = Console.ReadLine();
                    if (decimal.TryParse(tempInput, out decimal nuevaTemp))
                        almacen.Temperatura = nuevaTemp;

                    Console.Write($"Nueva humedad (actual: {almacen.Humedad}): ");
                    string humInput = Console.ReadLine();
                    if (decimal.TryParse(humInput, out decimal nuevaHum))
                        almacen.Humedad = nuevaHum;

                    contexto.SaveChanges();
                    Console.WriteLine("\nAlmacén modificado correctamente.");
                }
                else
                {
                    Console.WriteLine("No se encontró un almacén con ese ID.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }

            Console.WriteLine("\nPresione una tecla para volver...");
            Console.ReadKey();
        }

        static void EliminarAlmacen(TP2Context contexto)
        {
            Console.Clear();
            Console.WriteLine("=== ELIMINAR ALMACÉN ===");

            Console.Write("Ingrese el ID del almacén que desea eliminar: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var almacen = contexto.Almacens.Find(id);

                if (almacen != null)
                {
                    contexto.Almacens.Remove(almacen);
                    contexto.SaveChanges();
                    Console.WriteLine("\nAlmacén eliminado correctamente.");
                }
                else
                {
                    Console.WriteLine("No se encontró un almacén con ese ID.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }

            Console.WriteLine("\nPresione una tecla para volver...");
            Console.ReadKey();
        }

        static decimal? LeerDecimal()
        {
            string input = Console.ReadLine();
            if (decimal.TryParse(input, out decimal valor))
                return valor;
            return null;
        }
    }
}
