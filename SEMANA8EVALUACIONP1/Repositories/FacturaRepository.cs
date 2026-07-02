using System;
using System.Collections.Generic;
using System.Linq;
using SEMANA8EVALUACIONP1.Data;
using SEMANA8EVALUACIONP1.Models;

namespace SEMANA8EVALUACIONP1.Repositories
{
    public class FacturaRepository : IRepository<Factura>
    {
        private readonly FacturacionContext _context;

        public FacturaRepository(FacturacionContext context)
        {
            _context = context;
        }

        public List<Factura> GetAll()
        {
            return _context.Facturas.Include("Cliente").Include("DetallesFactura").ToList();
        }

        public Factura GetById(int id)
        {
            return _context.Facturas
                .Include("Cliente")
                .Include("DetallesFactura.Producto")
                .FirstOrDefault(f => f.FacturaId == id);
        }

        public void Add(Factura entity)
        {
            entity.FechaEmision = DateTime.Now;
            entity.Estado = "Activa";
            _context.Facturas.Add(entity);
        }

        public void Update(Factura entity)
        {
            var factura = _context.Facturas.Find(entity.FacturaId);
            if (factura != null)
            {
                factura.Total = entity.Total;
                factura.Estado = entity.Estado;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var factura = _context.Facturas.Find(id);
            if (factura != null)
            {
                factura.Estado = "Cancelada";
                _context.SaveChanges();
            }
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public List<Factura> GetFacturasPorCliente(int clienteId)
        {
            return _context.Facturas
                .Include("DetallesFactura.Producto")
                .Where(f => f.ClienteId == clienteId)
                .ToList();
        }
    }
}
