using Microsoft.AspNetCore.Mvc;
using CursosApi.Models;
using CursosApi.Services;

namespace CursosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        private readonly CursoService _service;

        public CursosController(CursoService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<Curso>> Get()
        {
            return _service.ObtenerTodos();
        }

        [HttpGet("{id}")]
        public ActionResult<Curso> GetById(int id)
        {
            var curso = _service.ObtenerPorId(id);

            if (curso == null)
            {
                return NotFound();
            }

            return curso;
        }

        [HttpPost]
        public ActionResult Post(Curso curso)
        {
            _service.Agregar(curso);

            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, Curso curso)
        {
            _service.Actualizar(id, curso);

            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _service.Eliminar(id);

            return Ok();
        }
    }
}