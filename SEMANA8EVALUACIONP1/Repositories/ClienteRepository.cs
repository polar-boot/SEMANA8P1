using System;
using System.Collections.Generic;
using System.Linq;
using SEMANA8EVALUACIONP1.Data;
using SEMANA8EVALUACIONP1.Models;

namespace SEMANA8EVALUACIONP1.Repositories
{
    public class ClienteRepository : IRepository<Cliente>
    {
        private readonly FacturacionContext _context;

        public ClienteRepository(FacturacionContext context)
        {
            _context = context;
        }

        public List<Cliente> GetAll()
        {
            return _context.Clientes.ToList();
        }

        public Cliente GetById(int id)
        {
            return _context.Clientes.Find(id);
        }

        public void Add(Cliente entity)
        {
            entity.FechaRegistro = DateTime.Now;
            _context.Clientes.Add(entity);
        }

        public void Update(Cliente entity)
        {
            var cliente = _context.Clientes.Find(entity.ClienteId);
            if (cliente != null)
            {
                cliente.Nombre = entity.Nombre;
                cliente.Email = entity.Email;
                cliente.Telefono = entity.Telefono;
                cliente.Direccion = entity.Direccion;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
            }
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
