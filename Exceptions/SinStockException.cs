using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SistemaVentas.Exceptions
{
    public class SinStockException : Exception
    { 
       public SinStockException(string mensaje) : base("El stock es insuficiente.")
        {
            
        }
    }
}
