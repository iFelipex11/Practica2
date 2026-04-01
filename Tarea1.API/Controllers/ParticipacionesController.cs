using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tarea1.API.Data;
using Tarea1.Shared.Entities;

namespace Tarea1.API.Controllers
{
    [ApiController]
    [Route("api/participaciones")]
    public class ParticipacionesController : ControllerBase
    {
        private readonly DataContext _context;

        public ParticipacionesController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            return Ok(await _context.Participaciones
                .Include(x => x.Voluntario)
                .Include(x => x.Proyecto)
                .ToListAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> Get(int id)
        {
            var data = await _context.Participaciones
                .Include(x => x.Voluntario)
                .Include(x => x.Proyecto)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Participacion model)
        {
            _context.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut]
        public async Task<ActionResult> Put(Participacion model)
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPatch("{id:int}")]
        public async Task<ActionResult> Patch(int id, Participacion model)
        {
            if (id != model.Id) return BadRequest();

            var existing = await _context.Participaciones.FindAsync(id);
            if (existing == null) return NotFound();

            if (model.VoluntarioId > 0)
                existing.VoluntarioId = model.VoluntarioId;

            if (model.ProyectoId > 0)
                existing.ProyectoId = model.ProyectoId;

            if (model.HorasRealizadas >= 0)
                existing.HorasRealizadas = model.HorasRealizadas;

            if (!string.IsNullOrWhiteSpace(model.ActividadesRealizadas))
                existing.ActividadesRealizadas = model.ActividadesRealizadas;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var rows = await _context.Participaciones
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync();

            if (rows == 0) return NotFound();

            return NoContent();
        }
    }
}
