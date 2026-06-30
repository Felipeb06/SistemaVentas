using SistemaVentas.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaVentas.Interfaces;

namespace SistemaVentas.Models
{
    public abstract  class Articulo : IGarantia
    {
        public string Codigo { get; set; }
        public string Modelo { get; set; }

        public decimal Precio { get; set; }

        public int Stock { get; set; } = 0;

        public abstract string GenerarTicketGarantia(Cliente cliente);

        public Articulo(string codigo, string modelo, decimal precio, int stock)
        {
            Codigo = codigo;
            Modelo = modelo;
            Precio = precio;
            Stock = stock;
        }

        public virtual void ProcesarVenta(Cliente cliente)
        {
            if(Stock <= 0) 
            { throw new SinStockException("No hay stock disponible."); }
            else if (cliente.Saldo < Precio)
            {
                throw new SaldoInsuficienteException("El saldo es insuficiente.");
            }
            else
            {
                Stock--;
                cliente.Saldo -= Precio;
            }


        }



        public override string ToString()
        {
            return $"Código: {Codigo}, Modelo: {Modelo}, Precio: ${Precio}, Stock: {Stock}";
        }



    }
}
