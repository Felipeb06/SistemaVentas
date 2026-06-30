using SistemaVentas.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SistemaVentas.Models
{
    public class ControlInalambrico : Articulo
    {
        public bool IncluyeUsb { get; set; } = false;
        
        public ControlInalambrico(string codigo, string modelo, decimal precio, int stock, bool incluyeUsb) : base(codigo, modelo, precio, stock)
        {
            IncluyeUsb = incluyeUsb;
            
        }


        public override void ProcesarVenta(Cliente cliente)
        {
            if(IncluyeUsb == true &&  cliente.EsPremium == true)
            {
                base.ProcesarVenta(cliente);
            }
            else if(IncluyeUsb == false)
            {
                throw new Exception("No se puede procesar la venta. El cliente no es premium o el control no incluye USB.");
            }

        }
        
       
        
        
        public override string ToString()
        {
            return $"Código: {Codigo}, Modelo: {Modelo}, Precio: ${Precio}, Stock: {Stock}, Incluye USB: {IncluyeUsb}";
        }



        public override string GenerarTicketGarantia(Cliente cliente)
        {
            
            if (cliente == null)
            {
                throw new Exception("El cliente no puede ser nulo.");
            }
            

            return $"Ticket de Garantía\nCliente: {cliente.Nombre}\nArtículo: {Modelo} \nIncluye usb: {IncluyeUsb}\nPrecio: ${Precio}\nFecha: {DateTime.Now.ToShortDateString()}\nGarantía: 2 años";

        }
    }
}
