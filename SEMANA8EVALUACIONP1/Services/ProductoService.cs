using System;
using System.Collections.Generic;
using SEMANA8EVALUACIONP1.Data;
using SEMANA8EVALUACIONP1.Models;
using SEMANA8EVALUACIONP1.Repositories;

namespace SEMANA8EVALUACIONP1.Services
{
    public class ProductoService
    {
        private readonly ProductoRepository _repository;

        public ProductoService()
        {
            _repository = new ProductoRepository(new FacturacionContext());
        }

        public List<Producto> ObtenerTodos()
        {
            return _repository.GetAll();
        }

        public Producto ObtenerPorId(int id)
        {
            return _repository.GetById(id);
        }

        public void Crear(Producto producto)
        {
            _repository.Add(producto);
            _repository.SaveChanges();
        }

        public void Actualizar(Producto producto)
        {
            _repository.Update(producto);
        }

        public void Eliminar(int id)
        {
            _repository.Delete(id);
            _repository.SaveChanges();
        }
    }
}
