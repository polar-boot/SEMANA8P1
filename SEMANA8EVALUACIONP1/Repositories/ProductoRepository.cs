using System;
using System.Collections.Generic;
using System.Linq;
using SEMANA8EVALUACIONP1.Data;
using SEMANA8EVALUACIONP1.Models;

namespace SEMANA8EVALUACIONP1.Repositories
{
    public class ProductoRepository : IRepository<Producto>
    {
        private readonly FacturacionContext _context;

        public ProductoRepository(FacturacionContext context)
        {
            _context = context;
        }

        public List<Producto> GetAll()
        {
            return _context.Productos.ToList();
        }

        public Producto GetById(int id)
        {
            return _context.Productos.Find(id);
        }

        public void Add(Producto entity)
        {
            entity.FechaCreacion = DateTime.Now;
            _context.Productos.Add(entity);
        }

        public void Update(Producto entity)
        {
            var producto = _context.Productos.Find(entity.ProductoId);
            if (producto != null)
            {
                producto.Nombre = entity.Nombre;
                producto.Descripcion = entity.Descripcion;
                producto.Precio = entity.Precio;
                producto.Stock = entity.Stock;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var producto = _context.Productos.Find(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
            }
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
