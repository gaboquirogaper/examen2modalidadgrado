using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestauranteAPI.Data;
using RestauranteAPI.Models;
using System.Linq;
using System.Threading.Tasks;

namespace RestauranteAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonalController : ControllerBase
    {
        private readonly RestauranteContext _context;

        public PersonalController(RestauranteContext context)
        {
            _context = context;
        }

        // a) Crear Empleado
        [HttpPost("CrearEmpleado")]
        public async Task<ActionResult<Empleado>> CrearEmpleado(Empleado emp)
        {
            _context.Empleados.Add(emp);
            await _context.SaveChangesAsync();
            return Ok(emp);
        }

        // b) Asignar Turno
        [HttpPost("AsignarTurno")]
        public async Task<ActionResult<Turno>> AsignarTurno(Turno turno)
        {
            if (!await _context.Empleados.AnyAsync(e => e.Id == turno.IdEmpleado))
                return BadRequest("El empleado no existe.");

            _context.Turnos.Add(turno);
            await _context.SaveChangesAsync();
            return Ok(turno);
        }

        // c) Listar Empleados con turnos
        [HttpGet("ListarConTurnos")]
        public async Task<ActionResult> ListarEmpleadosConTurnos()
        {
            var lista = await (from e in _context.Empleados
                               join t in _context.Turnos on e.Id equals t.IdEmpleado
                               select new
                               {
                                   Empleado = e.Nombre,
                                   Cargo = e.Cargo,
                                   Inicio = t.Fecha_inicio,
                                   Fin = t.Fecha_fin
                               }).ToListAsync();
            return Ok(lista);
        }

        // d) Buscar un empleado y mostrar Turno
        [HttpGet("Buscar/{idEmpleado}")]
        public async Task<ActionResult> BuscarEmpleado(int idEmpleado)
        {
            var resultado = await (from e in _context.Empleados
                                   join t in _context.Turnos on e.Id equals t.IdEmpleado
                                   where e.Id == idEmpleado
                                   select new { e.Nombre, e.Cargo, t.Fecha_inicio, t.Fecha_fin })
                                   .FirstOrDefaultAsync();

            if (resultado == null) return NotFound("No encontrado.");
            return Ok(resultado);
        }
    }
}