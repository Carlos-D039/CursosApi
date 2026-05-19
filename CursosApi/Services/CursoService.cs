using CursosApi.Models;

namespace CursosApi.Services
{
    public class CursoService
    {
        private List<Curso> cursos = new List<Curso>()
        {
            new Curso { Id = 1, Nombre = "Biología", Docente = "Ricardo Silva", Activo = true },
            new Curso { Id = 2, Nombre = "Física", Docente = "Juan Carlos Pérez", Activo = true },
            new Curso { Id = 3, Nombre = "Matemáticas", Docente = "Elena Rostova", Activo = false }
        };

        public List<Curso> ObtenerTodos()
        {
            return cursos;
        }

        public Curso? ObtenerPorId(int id)
        {
            return cursos.FirstOrDefault(c => c.Id == id);
        }

        public void Agregar(Curso curso)
        {
            cursos.Add(curso);
        }

        public void Actualizar(int id, Curso cursoActualizado)
        {
            var curso = ObtenerPorId(id);

            if (curso != null)
            {
                curso.Nombre = cursoActualizado.Nombre;
                curso.Docente = cursoActualizado.Docente;
                curso.Activo = cursoActualizado.Activo;
            }
        }

        public void Eliminar(int id)
        {
            var curso = ObtenerPorId(id);

            if (curso != null)
            {
                cursos.Remove(curso);
            }
        }
    }
}