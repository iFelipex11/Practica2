using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tarea1.API.Data;
using Tarea1.Shared.Entities;

namespace Tarea1.API.Controllers
{
    [ApiController]
    [Route("api/voluntarios")]
    public class VoluntariosController : ControllerBase
    {
        private readonly DataContext _context;

        public VoluntariosController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            return Ok(await _context.Voluntarios.ToListAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> Get(int id)
        {
            var data = await _context.Voluntarios
                .Include(x => x.Participaciones)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Voluntario model)
        {
            _context.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut]
        public async Task<ActionResult> Put(Voluntario model)
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPatch("{id:int}")]
        public async Task<ActionResult> Patch(int id, Voluntario model)
        {
            if (id != model.Id) return BadRequest();

            var existing = await _context.Voluntarios.FindAsync(id);
            if (existing == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(model.Nombre))
                existing.Nombre = model.Nombre;

            if (!string.IsNullOrWhiteSpace(model.Nacionalidad))
                existing.Nacionalidad = model.Nacionalidad;

            if (!string.IsNullOrWhiteSpace(model.Profesion))
                existing.Profesion = model.Profesion;

            if (!string.IsNullOrWhiteSpace(model.Idiomas))
                existing.Idiomas = model.Idiomas;

            if (!string.IsNullOrWhiteSpace(model.AreasInteres))
                existing.AreasInteres = model.AreasInteres;

            if (!string.IsNullOrWhiteSpace(model.DisponibilidadTiempo))
                existing.DisponibilidadTiempo = model.DisponibilidadTiempo;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var rows = await _context.Voluntarios
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync();

            if (rows == 0) return NotFound();

            return NoContent();
        }
    }
}
