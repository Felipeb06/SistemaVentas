using SistemaVentas.Exceptions;
using SistemaVentas.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SistemaVentas.Servicios
{
    public class Tienda
    {
        public List<Articulo> Articulos { get; set; } = new List<Articulo>();

        public void AgregarArticulo(Articulo articulo)
        {
            Articulos.Add(articulo);
        }


        public List<Articulo> ObtenerCatalogo()
        {
            return Articulos;
        }

        public string VenderArticulo(string codigoArticulo, Cliente cliente)
        {
            var articulo = Articulos.FirstOrDefault(a => a.Codigo == codigoArticulo);

            if (articulo == null)
            {
                throw new Exception("El artículo no existe en el catálogo.");
            }

            return articulo.GenerarTicketGarantia(cliente);
            
        }

            
        public int ConsultarStock(string codigoArticulo)
        {
            var articulo = Articulos.FirstOrDefault(a => a.Codigo == codigoArticulo);
            if (articulo == null) {
                throw new SinStockException("El artículo no existe en el catálogo.");
            }
            else
            {
                return articulo.Stock;
            }
                
        }



    }
}
