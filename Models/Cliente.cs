using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SistemaVentas.Models
{
    public class Cliente
    {
        public string Nombre { get; set; }

        public decimal Saldo { get; set; }

        public bool EsPremium { get; set; } = false;

        public Cliente(string nombre, decimal saldo, bool esPremium)
        {
            Nombre = nombre;
            Saldo = saldo;
            EsPremium = esPremium;
        }

        public override string ToString()
        {
            return $"Nombre: {Nombre} , Saldo Disponible: {Saldo}, Es Premium: {EsPremium}";
        }
    }
}
