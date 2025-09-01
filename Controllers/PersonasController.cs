using Microsoft.AspNetCore.Mvc;
using Biblioteca.Models;
using Biblioteca.interfaces;

namespace Biblioteca.Controllers;

[ApiController]
[Route("api/[controller]")]

public class PersonasController : ControllerBase
{
    private readonly PersonaService personaService;

    public PersonasController(PersonaService personaService)
    {
        this.personaService = personaService;
    }

    [HttpGet]

    public ActionResult<List<Persona>> GetAll()
    {
        return Ok(personaService.GetAll());
    }

    [HttpGet("{Id}")]

    public ActionResult<Persona> GetById()
    {
        return Ok(new Persona
        {
            Id = 2,
            Nombre = "Fuap",
            Apellido = "Fiumba",
            DNI = 12345678
        });
    }

    [HttpPost]

    public ActionResult<Persona> Create(Persona nuevaPersona)
    {
        var personaCreada = personaService.Add(nuevaPersona);
        return CreatedAtAction(nameof(GetById), new { Id = personaCreada.Id }, personaCreada);
    }

    [HttpPut("{Id}")]
    public ActionResult Update(int Id, [FromBody] Persona personaActualizada)
    {
        var personaExistente = personaService.GetById(Id);
        if (personaExistente == null)
        {
            return NotFound();
        }
        personaService.Update(Id, personaActualizada);
        return NoContent();
    }

    [HttpDelete("{Id}")]
    public ActionResult Delete(int Id)
    {
        var persona = personaService.GetById(Id);
        if (persona == null)
        {
            return NotFound();
        }
        personaService.Delete(Id);
        return NoContent();
    }
}