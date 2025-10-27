using ExemploMatricula.DTOs;
using ExemploMatricula.Entidades;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExemploMatricula.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatriculasController : ControllerBase
    {
        private static List<Entidades.Aluno> _alunos = new() {
            new Entidades.Aluno {Id = 1, Nome = "Maria"},
            new Entidades.Aluno {Id = 2, Nome = "João"},
            new Entidades.Aluno {Id = 3, Nome = "Ana"},
            new Entidades.Aluno {Id = 4, Nome = "Ana"}
        };
        private static List<Entidades.Disciplina> _disciplinas = new() {
            new Entidades.Disciplina {Id = 1, Nome = "Redes" },
            new Entidades.Disciplina {Id = 2, Nome = "Linguagem de programação"},
            new Entidades.Disciplina {Id = 3, Nome = "PO"},
            new Entidades.Disciplina {Id = 4, Nome = "Banco de Dados"}
        };
        private static List<Matricula> _matriculas = new();
        private static int _contadorMatriculaId = 1;



        [HttpPost]
        public IActionResult Matricular([FromBody] MatriculaDto matriculaDto)
        {
            var aluno = _alunos.FirstOrDefault(a => a.Id == matriculaDto.AlunoId);
            if (aluno == null)
            {
                return NotFound(new { Message = "Aluno não encontrado." });
            }

            var disciplina = _disciplinas.FirstOrDefault(d => d.Id == matriculaDto.DisciplinaId);
            if (disciplina == null)
            {
                return NotFound(new { Message = "Disciplina não encontrada." });
            }

            var matriculaExistente = _matriculas.Any(m => m.Aluno.Id == aluno.Id && m.Disciplina.Id == disciplina.Id);
            if (matriculaExistente)
            {
                return Conflict(new { Message = "Este aluno já está matriculado nesta disciplina." });
            }


            var novaMatricula = new Matricula
            {
                Id = _contadorMatriculaId++,
                Aluno = aluno,
                Disciplina = disciplina
            };
            _matriculas.Add(novaMatricula);
            return CreatedAtAction(nameof(ObterMatriculaPorId), new { id = novaMatricula.Id }, novaMatricula);
        }
        [HttpGet("{id:int}")]
        public IActionResult ObterMatriculaPorId(int id)
        {
            var matricula = _matriculas.FirstOrDefault(m => m.Id == id);
            if (matricula == null)
            {
                return NotFound(new { Message = "Matrícula não encontrada." });
            }
            return Ok(matricula);
        }


        [HttpGet]
        public IActionResult ListarTodos()
        {
            return Ok(_matriculas);
        }


        [HttpGet("aluno/{alunoId:int}")]
        public IActionResult BuscarPorAluno(int alunoId)
        {
            if (!_alunos.Any(a => a.Id == alunoId))
            {
                return NotFound(new { Message = $"Aluno com ID {alunoId} não encontrado." });
            }

            var matriculasDoAluno = _matriculas.Where(m => m.Aluno.Id == alunoId).ToList();
            return Ok(matriculasDoAluno);
        }


        [HttpGet("disciplina/{disciplinaId:int}")]
        public IActionResult BuscarPorDisciplina(int disciplinaId)
        {
            if (!_disciplinas.Any(d => d.Id == disciplinaId))
            {
                return NotFound(new { Message = $"Disciplina com ID {disciplinaId} não encontrada." });
            }

            var matriculasNaDisciplina = _matriculas.Where(m => m.Disciplina.Id == disciplinaId).ToList();
            var alunosNaDisciplina = matriculasNaDisciplina.Select(m => m.Aluno).ToList();
            return Ok(alunosNaDisciplina);
        }


        [HttpDelete("{id:int}")]
        public IActionResult Excluir(int id)
        {
            var matricula = _matriculas.FirstOrDefault(m => m.Id == id);
            if (matricula == null)
            {
                return NotFound(new { Message = "Matrícula não encontrada." });
            }

            _matriculas.Remove(matricula);
            return NoContent();
        }
    }
}
