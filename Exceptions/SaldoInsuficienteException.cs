using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SistemaVentas.Exceptions
{
    public class SaldoInsuficienteException : Exception
    {
        public SaldoInsuficienteException(string mensaje) : base("El saldo es insuficiente.")
        {
            
        }
    }
}
