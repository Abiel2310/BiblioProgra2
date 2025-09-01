using Biblioteca.Models;
using Biblioteca.interfaces;
using System.Text.Json;

namespace Biblioteca.Services
{
    public class PersonaFileService : IPersonaService
    {
        private readonly IFileStorageService _fileStorageService;
        private const string FilePath = "Data/personas.json";

        public PersonaFileService(IFileStorageService fileStorageService)
        {
            _fileStorageService = fileStorageService;
        }

        public List<Persona> GetAll()
        {
            var fileContent = _fileStorageService.Read(FilePath);
            return JsonSerializer.Deserialize<List<Persona>>(fileContent) ?? new List<Persona>();
        }

        public Persona? GetById(int id)
        {
            var personas = GetAll();
            return personas.FirstOrDefault(p => p.Id == id);
        }

        public Persona Add(Persona nuevaPersona)
        {
            var personas = GetAll();
            nuevaPersona.Id = personas.Any() ? personas.Max(p => p.Id) + 1 : 1;
            personas.Add(nuevaPersona);
            SaveChanges(personas);
            return nuevaPersona;
        }

        public void Update(int id, Persona personaActualizada)
        {
            var personas = GetAll();
            var index = personas.FindIndex(p => p.Id == id);
            if (index != -1)
            {
                personaActualizada.Id = id;
                personas[index] = personaActualizada;
                SaveChanges(personas);
            }
        }

        public void Delete(int id)
        {
            var personas = GetAll();
            var personaAEliminar = personas.FirstOrDefault(p => p.Id == id);
            if (personaAEliminar != null)
            {
                personas.Remove(personaAEliminar);
                SaveChanges(personas);
            }
        }

        private void SaveChanges(List<Persona> personas)
        {
            var fileContent = JsonSerializer.Serialize(personas, new JsonSerializerOptions { WriteIndented = true });
            _fileStorageService.Write(FilePath, fileContent);
        }
    }

    public interface IPersonaService
    {
    }
}