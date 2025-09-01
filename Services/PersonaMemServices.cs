using Biblioteca.Models;
using Biblioteca.interfaces;

namespace Biblioteca.Services
{
    public class PersonaMemServices : PersonaService
    {
        private List<Persona> listaPersonas = new List<Persona>
        {
            new Persona
            {
                Id = 1,
                Nombre = "Juan",
                Apellido = "Perez",
                DNI = 12345678
            },
            new Persona
            {
                Id = 3,
                Nombre = "Ana",
                Apellido = "Gomez",
                DNI = 87654321
            },
            new Persona
            {
                Id = 4,
                Nombre = "Luis",
                Apellido = "Martinez",
                DNI = 11223344
            }
        };

        public Persona Add(Persona p)
        {
            p.Id = listaPersonas.Max(x => x.Id) + 1;
            listaPersonas.Add(p);
            return p;
        }

        public void Delete(int id)
        {
            var persona = listaPersonas.FirstOrDefault(x => x.Id == id);
            if (persona != null)
            {
                listaPersonas.Remove(persona);
            }
        }

        public List<Persona> GetAll()
        {
            return listaPersonas;
        }

        public Persona GetById(int id)
        {
            var persona = listaPersonas.FirstOrDefault(x => x.Id == id);
            return persona;
        }

        public Persona Update(int id, Persona p)
        {
            var persona = listaPersonas.FirstOrDefault(x => x.Id == id);
            if (persona != null)
            {
                persona.Nombre = p.Nombre;
                persona.Apellido = p.Apellido;
                persona.DNI = p.DNI;
            }
            return persona;
        }
    }
}