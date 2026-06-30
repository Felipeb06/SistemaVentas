using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SistemaVentas.Exceptions;
using SistemaVentas.Interfaces;
using SistemaVentas.Models;

namespace SistemaVentas.Models
{
    public class Monitores : Articulo, IGarantia
    {
        public int Hz { get; set; }

        public Monitores(string codigo, string modelo, decimal precio, int stock, int hz = 60) : base(codigo, modelo, precio, stock)
        {
            Hz = hz;
        }

        public override string ToString()
        {
            return $"Código: {Codigo}, Modelo: {Modelo}, Precio: ${Precio}, Stock: {Stock}, Hz: {Hz}";
        }

        public override string GenerarTicketGarantia(Cliente cliente)
        {
            if (cliente == null)
            {
                throw new Exception("El cliente no puede ser nulo.");
            }

            return $"Ticket de Garantía\nCliente: {cliente.Nombre}\nArtículo: {Modelo}\nPrecio: ${Precio}\nFecha: {DateTime.Now.ToShortDateString()}\nGarantía: 2 años";

        }
    }
}
