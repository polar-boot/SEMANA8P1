using System;
using System.Collections.Generic;
using SEMANA8EVALUACIONP1.Data;
using SEMANA8EVALUACIONP1.Models;
using SEMANA8EVALUACIONP1.Repositories;

namespace SEMANA8EVALUACIONP1.Services
{
    public class FacturaService
    {
        private readonly FacturaRepository _repository;

        public FacturaService()
        {
            _repository = new FacturaRepository(new FacturacionContext());
        }

        public List<Factura> ObtenerTodas()
        {
            return _repository.GetAll();
        }

        public Factura ObtenerPorId(int id)
        {
            return _repository.GetById(id);
        }

        public void Crear(Factura factura)
        {
            _repository.Add(factura);
            _repository.SaveChanges();
        }

        public void Actualizar(Factura factura)
        {
            _repository.Update(factura);
        }

        public void Eliminar(int id)
        {
            _repository.Delete(id);
            _repository.SaveChanges();
        }

        public List<Factura> ObtenerFacturasPorCliente(int clienteId)
        {
            return _repository.GetFacturasPorCliente(clienteId);
        }
    }
}
