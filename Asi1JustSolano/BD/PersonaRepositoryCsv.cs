using Asi1JustSolano.Modelos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace Asi1JustSolano.BD
{
    public class PersonaRepositoryCsv
    {
        private readonly string _path;

        public PersonaRepositoryCsv()
        {
            // App_Data/personas.csv
            _path = HttpContext.Current.Server.MapPath("~/App_Data/personas.csv");
        }

        public List<Persona> Listar()
        {
            try
            {
                if (!File.Exists(_path))
                    return new List<Persona>();

                var lineas = File.ReadAllLines(_path);
                var lista = new List<Persona>();

                foreach (var l in lineas)
                {
                    if (string.IsNullOrWhiteSpace(l)) continue;

                    var p = l.Split(';');
                    if (p.Length < 6) continue;

                    lista.Add(new Persona
                    {
                        Id = int.Parse(p[0]),
                        Nombre = p[1],
                        Apellido = p[2],
                        Correo = p[3],
                        Telefono = p[4],
                        Direccion = p[5]
                    });
                }

                return lista.OrderBy(x => x.Id).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al leer el archivo CSV de personas: " + ex.Message, ex);
            }
        }

        public void GuardarTodo(List<Persona> personas)
        {
            try
            {
                var lineas = personas.Select(x =>
                    $"{x.Id};{Limpiar(x.Nombre)};{Limpiar(x.Apellido)};{Limpiar(x.Correo)};{Limpiar(x.Telefono)};{Limpiar(x.Direccion)}"
                ).ToArray();

                File.WriteAllLines(_path, lineas);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al escribir el archivo CSV de personas: " + ex.Message, ex);
            }
        }

        private string Limpiar(string valor)
        {
            if (valor == null) return "";
            // evita romper CSV
            return valor.Replace(";", " ").Replace("\r", " ").Replace("\n", " ").Trim();
        }
    }
}