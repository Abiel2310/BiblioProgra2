using Biblioteca.Models;

namespace Biblioteca.interfaces
{
    public interface PersonaService
    {
        List<Persona> GetAll();
        Persona GetById(int id);
        Persona Update(int id, Persona p);
        void Delete(int id);
        Persona Add(Persona p);
    }
};