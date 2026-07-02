using System;
using System.Collections.Generic;
using SEMANA8EVALUACIONP1.Data;
using SEMANA8EVALUACIONP1.Models;
using SEMANA8EVALUACIONP1.Repositories;

namespace SEMANA8EVALUACIONP1.Services
{
    public class ClienteService
    {
        private readonly ClienteRepository _repository;

        public ClienteService()
        {
            _repository = new ClienteRepository(new FacturacionContext());
        }

        public List<Cliente> ObtenerTodos()
        {
            return _repository.GetAll();
        }

        public Cliente ObtenerPorId(int id)
        {
            return _repository.GetById(id);
        }

        public void Crear(Cliente cliente)
        {
            _repository.Add(cliente);
            _repository.SaveChanges();
        }

        public void Actualizar(Cliente cliente)
        {
            _repository.Update(cliente);
        }

        public void Eliminar(int id)
        {
            _repository.Delete(id);
            _repository.SaveChanges();
        }
    }
}
