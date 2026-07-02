using System;
using System.Collections.Generic;
using SEMANA8EVALUACIONP1.Data;
using SEMANA8EVALUACIONP1.Models;
using SEMANA8EVALUACIONP1.Repositories;

namespace SEMANA8EVALUACIONP1.Services
{
    public class DetalleFacturaService
    {
        private readonly DetalleFacturaRepository _repository;

        public DetalleFacturaService()
        {
            _repository = new DetalleFacturaRepository(new FacturacionContext());
        }

        public List<DetalleFactura> ObtenerTodos()
        {
            return _repository.GetAll();
        }

        public DetalleFactura ObtenerPorId(int id)
        {
            return _repository.GetById(id);
        }

        public void Crear(DetalleFactura detalleFactura)
        {
            _repository.Add(detalleFactura);
            _repository.SaveChanges();
        }

        public void Actualizar(DetalleFactura detalleFactura)
        {
            _repository.Update(detalleFactura);
        }

        public void Eliminar(int id)
        {
            _repository.Delete(id);
            _repository.SaveChanges();
        }
    }
}
