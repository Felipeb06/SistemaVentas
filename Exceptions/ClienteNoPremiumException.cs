using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SistemaVentas.Exceptions
{
    public class ClienteNoPremiumException : Exception
    {
        public ClienteNoPremiumException(string mensaje) : base("El cliente no es premium.")
        {
            
        }
    }
}
