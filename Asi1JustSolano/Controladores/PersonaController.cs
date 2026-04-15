using Asi1JustSolano.BD;
using Asi1JustSolano.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Asi1JustSolano.Controladores
{
    public class PersonaController
    {
        private readonly PersonaRepositoryCsv _repo = new PersonaRepositoryCsv();

        public List<Persona> Listar() => _repo.Listar();

        public void Agregar(Persona persona)
        {
            var lista = _repo.Listar();

            int nuevoId = (lista.Count == 0) ? 1 : lista.Max(x => x.Id) + 1;
            persona.Id = nuevoId;

            lista.Add(persona);
            _repo.GuardarTodo(lista);
        }

        public void Editar(Persona persona)
        {
            var lista = _repo.Listar();
            var actual = lista.FirstOrDefault(x => x.Id == persona.Id);
            if (actual == null) throw new Exception("No se encontró la persona a editar.");

            actual.Nombre = persona.Nombre;
            actual.Apellido = persona.Apellido;
            actual.Correo = persona.Correo;
            actual.Telefono = persona.Telefono;
            actual.Direccion = persona.Direccion;

            _repo.GuardarTodo(lista);
        }

        public void Eliminar(int id)
        {
            var lista = _repo.Listar();
            var nueva = lista.Where(x => x.Id != id).ToList();
            _repo.GuardarTodo(nueva);
        }

        public Persona ObtenerPorId(int id)
        {
            return _repo.Listar().FirstOrDefault(x => x.Id == id);
        }
    }
}