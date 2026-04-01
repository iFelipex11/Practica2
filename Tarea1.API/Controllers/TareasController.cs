using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tarea1.API.Data;
using Tarea1.Shared.Entities;

namespace Tarea1.API.Controllers
{
    [ApiController]
    [Route("api/tareas")]
    public class TareasController : ControllerBase
    {
        private readonly DataContext _context;

        public TareasController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            return Ok(await _context.Tareas
                .Include(x => x.Proyecto)
                .ToListAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> Get(int id)
        {
            var data = await _context.Tareas
                .Include(x => x.Proyecto)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Tarea model)
        {
            _context.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut]
        public async Task<ActionResult> Put(Tarea model)
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPatch("{id:int}")]
        public async Task<ActionResult> Patch(int id, Tarea model)
        {
            if (id != model.Id) return BadRequest();

            var existing = await _context.Tareas.FindAsync(id);
            if (existing == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(model.Nombre))
                existing.Nombre = model.Nombre;

            if (!string.IsNullOrWhiteSpace(model.Detalle))
                existing.Detalle = model.Detalle;

            if (!string.IsNullOrWhiteSpace(model.Tiempo))
                existing.Tiempo = model.Tiempo;

            if (!string.IsNullOrWhiteSpace(model.Lugar))
                existing.Lugar = model.Lugar;

            if (!string.IsNullOrWhiteSpace(model.ResponsableAsignado))
                existing.ResponsableAsignado = model.ResponsableAsignado;

            if (model.ProyectoId > 0)
                existing.ProyectoId = model.ProyectoId;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var rows = await _context.Tareas
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync();

            if (rows == 0) return NotFound();

            return NoContent();
        }
    }
}
