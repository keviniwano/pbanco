using Microsoft.AspNetCore.Mvc;
using Projeto.API.DTO.Request;
using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces;
using Projeto.Domain.Interfaces.Atividade;

namespace Projeto.API.Controllers
{
    [ApiController]
    [Route("{controller}")]
    public class CursoController : Controller
    {
        private readonly ICursoService _cursoService;

        public CursoController(ICursoService cursoService)
        {
            _cursoService = cursoService;
        }

        [HttpGet("api/curso/obter-todos")]
        public IActionResult ObterTodos()
        {
            var cursos = _cursoService.ObterTodos();

            if (cursos is null || !cursos.Any())
                return NotFound("Nenhum curso encontrado");

            return Ok(cursos);
        }

        [HttpGet("api/curso/obter-por-id/{idCurso}")]
        public IActionResult ObterPorId(int idCurso)
        {
            var curso = _cursoService.ObterPorId(idCurso);

            if (curso is null)
                return NotFound("Curso não encontrado");

            return Ok(curso);
        }

        [HttpPost("api/curso/adicionar")]
        public IActionResult Adicionar(NovoCursoRequest novoCursoRequest)
        {
            var novoCurso = new Curso(
                novoCursoRequest.idCurso,
                novoCursoRequest.nome,
                novoCursoRequest.nomeCoordenador,
                novoCursoRequest.ativo
            );

            _cursoService.Adicionar(novoCurso);

            return Ok("Curso adicionado com sucesso");
        }

        [HttpPut("api/curso/atualizar")]
        public IActionResult Atualizar(AtualizarCursoRequest atualizarCursoRequest)
        {
            var cursoExistente = _cursoService.ObterPorId(atualizarCursoRequest.idCurso);
            if (cursoExistente is null)
                return NotFound("Curso não encontrado");

            var cursoAtualizado = new Curso(
                atualizarCursoRequest.idCurso,
                atualizarCursoRequest.nome,
                atualizarCursoRequest.nomeCoordenador,
                atualizarCursoRequest.ativo
            );

            _cursoService.Atualizar(cursoAtualizado);

            return Ok("Curso atualizado com sucesso");
        }

        [HttpDelete("api/curso/remover/{idCurso}")]
        public IActionResult Remover(int idCurso)
        {
            var curso = _cursoService.ObterPorId(idCurso);
            if (curso is null)
                return NotFound("Curso não encontrado");

            _cursoService.Deletar(idCurso);

            return NoContent();
        }
    }
}
