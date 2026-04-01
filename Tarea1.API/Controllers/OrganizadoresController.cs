using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tarea1.API.Data;
using Tarea1.Shared.Entities;

namespace Tarea1.API.Controllers
{
    [ApiController]
    [Route("api/organizadores")]
    public class OrganizadoresController : ControllerBase
    {
        private readonly DataContext _context;

        public OrganizadoresController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            return Ok(await _context.Organizadores.ToListAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> Get(int id)
        {
            var data = await _context.Organizadores.FirstOrDefaultAsync(x => x.Id == id);
            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Organizador model)
        {
            _context.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut]
        public async Task<ActionResult> Put(Organizador model)
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPatch("{id:int}")]
        public async Task<ActionResult> Patch(int id, Organizador model)
        {
            if (id != model.Id) return BadRequest();

            var existing = await _context.Organizadores.FindAsync(id);
            if (existing == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(model.Nombre))
                existing.Nombre = model.Nombre;

            if (!string.IsNullOrWhiteSpace(model.Contacto))
                existing.Contacto = model.Contacto;

            if (!string.IsNullOrWhiteSpace(model.TipoProyectos))
                existing.TipoProyectos = model.TipoProyectos;

            if (!string.IsNullOrWhiteSpace(model.HistorialImpactoSocial))
                existing.HistorialImpactoSocial = model.HistorialImpactoSocial;

            if (!string.IsNullOrWhiteSpace(model.DisponibilidadNuevosProgramas))
                existing.DisponibilidadNuevosProgramas = model.DisponibilidadNuevosProgramas;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var rows = await _context.Organizadores
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync();

            if (rows == 0) return NotFound();

            return NoContent();
        }
    }
}
