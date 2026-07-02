using System;
using System.Collections.Generic;

namespace SEMANA8EVALUACIONP1.Models
{
    public class Cliente
    {
        public int ClienteId { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
    }
}
