using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tarea1.API.Data;
using Tarea1.Shared.Entities;

namespace Tarea1.API.Controllers
{
    [ApiController]
    [Route("api/proyectos")]
    public class ProyectosController : ControllerBase
    {
        private readonly DataContext _context;

        public ProyectosController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            return Ok(await _context.Proyectos
                .Include(x => x.Organizador)
                .ToListAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> Get(int id)
        {
            var data = await _context.Proyectos
                .Include(x => x.Organizador)
                .Include(x => x.Tareas)
                .Include(x => x.Participaciones)
                .Include(x => x.Evaluaciones)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Proyecto model)
        {
            _context.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut]
        public async Task<ActionResult> Put(Proyecto model)
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPatch("{id:int}")]
        public async Task<ActionResult> Patch(int id, Proyecto model)
        {
            if (id != model.Id) return BadRequest();

            var existing = await _context.Proyectos.FindAsync(id);
            if (existing == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(model.Nombre))
                existing.Nombre = model.Nombre;

            if (!string.IsNullOrWhiteSpace(model.Categoria))
                existing.Categoria = model.Categoria;

            if (!string.IsNullOrWhiteSpace(model.UbicacionGeografica))
                existing.UbicacionGeografica = model.UbicacionGeografica;

            if (model.DuracionEstimadaDias > 0)
                existing.DuracionEstimadaDias = model.DuracionEstimadaDias;

            if (model.EdadMinima >= 0)
                existing.EdadMinima = model.EdadMinima;

            if (!string.IsNullOrWhiteSpace(model.HabilidadesRequeridas))
                existing.HabilidadesRequeridas = model.HabilidadesRequeridas;

            if (!string.IsNullOrWhiteSpace(model.DisponibilidadMinima))
                existing.DisponibilidadMinima = model.DisponibilidadMinima;

            if (!string.IsNullOrWhiteSpace(model.ResponsableProyecto))
                existing.ResponsableProyecto = model.ResponsableProyecto;

            if (model.OrganizadorId > 0)
                existing.OrganizadorId = model.OrganizadorId;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var rows = await _context.Proyectos
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync();

            if (rows == 0) return NotFound();

            return NoContent();
        }
    }
}
