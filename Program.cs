using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SistemaVentas.Servicios;
using SistemaVentas.Models;
using SistemaVentas.Exceptions;



namespace SistemaVentas;

class Program
{
    static readonly Tienda MiTienda = new();

    static void Main(string[] args)
    {
        // Artículos hardcodeados sin ninguna referencia a tiempos o fechas
        MiTienda.AgregarArticulo(new Monitores(
            "MON-01", "Monitor Curvo 27 Pulgadas", 350000m, 5, 144)); 

        MiTienda.AgregarArticulo(new ControlInalambrico(
            "CTRL-99", "Joystick Pro Wireless", 85000m, 2, true));  

        MostrarMenu();
    }

    static void MostrarMenu()
    {
        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("\n--- TIENDA DE HARDWARE ---");
            Console.WriteLine("1. Listar catálogo");
            Console.WriteLine("2. Ingresar nuevo Monitor");
            Console.WriteLine("3. Ingresar nuevo Control Inalámbrico");
            Console.WriteLine("4. Procesar Venta (Comprar artículo)");
            Console.WriteLine("5. Consultar Stock");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");

            switch (Console.ReadLine())
            {
                case "1": ListarCatalogo(); break;
                case "2": IngresarMonitor(); break;
                case "3": IngresarControl(); break;
                case "4": ProcesarVenta(); break;
                case "5": ConsultarStock(); break;
                case "0": continuar = false; break;
                default: Console.WriteLine("Opción no válida."); break;
            }
        }
    }

    static void ListarCatalogo()
    {
        foreach (var articulo in MiTienda.ObtenerCatalogo())
            Console.WriteLine(articulo);
    }

    static void IngresarMonitor()
    {
        Console.Write("Código: "); var codigo = Console.ReadLine()!;
        Console.Write("Modelo: "); var modelo = Console.ReadLine()!;
        Console.Write("Precio Base: $"); var precio = decimal.Parse(Console.ReadLine()!);
        Console.Write("Stock Inicial: "); var stock = int.Parse(Console.ReadLine()!);
        Console.Write("Tasa de refresco (Hz): "); var hz = int.Parse(Console.ReadLine()!);

        MiTienda.AgregarArticulo(new Monitores(codigo, modelo, precio, stock, hz));
        Console.WriteLine("Monitor agregado al catálogo.");
    }

    static void IngresarControl()
    {
        Console.Write("Código: "); var codigo = Console.ReadLine()!;
        Console.Write("Modelo: "); var modelo = Console.ReadLine()!;
        Console.Write("Precio Base: $"); var precio = decimal.Parse(Console.ReadLine()!);
        Console.Write("Stock Inicial: "); var stock = int.Parse(Console.ReadLine()!);
        Console.Write("¿Incluye USB? (s/n): "); var incluyeUsb = Console.ReadLine()!.ToLower() == "s";

        MiTienda.AgregarArticulo(new ControlInalambrico(codigo, modelo, precio, stock, incluyeUsb));
        Console.WriteLine("Control Inalámbrico agregado al catálogo.");
    }

    static void ProcesarVenta()
    {
        Console.WriteLine("\n--- DATOS DEL CLIENTE ---");
        Console.Write("Nombre: "); var nombre = Console.ReadLine()!;
        Console.Write("Saldo disponible: $"); var saldo = decimal.Parse(Console.ReadLine()!);
        Console.Write("¿Es usuario Premium? (s/n): "); var esPremium = Console.ReadLine()!.ToLower() == "s";

        Cliente clienteActual = new Cliente(nombre, saldo, esPremium);

        Console.Write("\nIngrese el código del artículo a comprar: ");
        var codigoArticulo = Console.ReadLine()!;

        try
        {
            // Este método debe restar el stock, restar el saldo del cliente y devolver el ticket de garantía
            string ticket = MiTienda.VenderArticulo(codigoArticulo, clienteActual);
            Console.WriteLine("\n¡Venta exitosa!");
            Console.WriteLine(ticket);
            Console.WriteLine($"Saldo restante de {clienteActual.Nombre}: ${clienteActual.Saldo}");
        }
       
        catch (SaldoInsuficienteException ex)
        {
            Console.WriteLine($"\nError en la venta: {ex.Message}");
        }
        catch (SinStockException ex)
        {
            Console.WriteLine($"\nError en la venta: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError inesperado: {ex.Message}");
        }
    }

    static void ConsultarStock()
    {
        Console.Write("Ingrese el código del artículo: "); var codigo = Console.ReadLine()!;

        try
        {
            int stockDisponible = MiTienda.ConsultarStock(codigo);
            Console.WriteLine($"Unidades disponibles: {stockDisponible}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
