using System;
using System.Collections.Generic;
using System.Linq;
using SEMANA8EVALUACIONP1.Data;
using SEMANA8EVALUACIONP1.Models;

namespace SEMANA8EVALUACIONP1.Repositories
{
    public class DetalleFacturaRepository : IRepository<DetalleFactura>
    {
        private readonly FacturacionContext _context;

        public DetalleFacturaRepository(FacturacionContext context)
        {
            _context = context;
        }

        public List<DetalleFactura> GetAll()
        {
            return _context.DetallesFactura
                .Include("Factura")
                .Include("Producto")
                .ToList();
        }

        public DetalleFactura GetById(int id)
        {
            return _context.DetallesFactura
                .Include("Factura")
                .Include("Producto")
                .FirstOrDefault(d => d.DetalleFacturaId == id);
        }

        public void Add(DetalleFactura entity)
        {
            entity.Subtotal = entity.Cantidad * entity.PrecioUnitario;
            _context.DetallesFactura.Add(entity);
        }

        public void Update(DetalleFactura entity)
        {
            var detalle = _context.DetallesFactura.Find(entity.DetalleFacturaId);
            if (detalle != null)
            {
                detalle.Cantidad = entity.Cantidad;
                detalle.PrecioUnitario = entity.PrecioUnitario;
                detalle.Subtotal = entity.Cantidad * entity.PrecioUnitario;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var detalle = _context.DetallesFactura.Find(id);
            if (detalle != null)
            {
                _context.DetallesFactura.Remove(detalle);
            }
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
