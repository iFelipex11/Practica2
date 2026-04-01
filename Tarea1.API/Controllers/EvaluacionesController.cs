using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tarea1.API.Data;
using Tarea1.Shared.Entities;

namespace Tarea1.API.Controllers
{
    [ApiController]
    [Route("api/evaluaciones")]
    public class EvaluacionesController : ControllerBase
    {
        private readonly DataContext _context;

        public EvaluacionesController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            return Ok(await _context.Evaluaciones
                .Include(x => x.Proyecto)
                .ToListAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> Get(int id)
        {
            var data = await _context.Evaluaciones
                .Include(x => x.Proyecto)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Evaluacion model)
        {
            _context.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut]
        public async Task<ActionResult> Put(Evaluacion model)
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPatch("{id:int}")]
        public async Task<ActionResult> Patch(int id, Evaluacion model)
        {
            if (id != model.Id) return BadRequest();

            var existing = await _context.Evaluaciones.FindAsync(id);
            if (existing == null) return NotFound();

            if (model.Calificacion >= 1 && model.Calificacion <= 5)
                existing.Calificacion = model.Calificacion;

            if (!string.IsNullOrWhiteSpace(model.Comentario))
                existing.Comentario = model.Comentario;

            if (!string.IsNullOrWhiteSpace(model.TipoEvaluador))
                existing.TipoEvaluador = model.TipoEvaluador;

            if (model.ProyectoId > 0)
                existing.ProyectoId = model.ProyectoId;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var rows = await _context.Evaluaciones
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync();

            if (rows == 0) return NotFound();

            return NoContent();
        }
    }
}
