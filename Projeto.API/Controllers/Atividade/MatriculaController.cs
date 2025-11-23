using Microsoft.AspNetCore.Mvc;
using Projeto.API.DTO.Request;
using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces;
using Projeto.Domain.Interfaces.Atividade;

namespace Projeto.API.Controllers
{
    [ApiController]
    [Route("{controller}")]
    public class MatriculaController : Controller
    {
        private readonly IMatriculaService _matriculaService;

        public MatriculaController(IMatriculaService matriculaService)
        {
            _matriculaService = matriculaService;
        }

        [HttpGet("api/matricula/obter-todas")]
        public IActionResult ObterTodas()
        {
            var matriculas = _matriculaService.ObterTodas();

            if (matriculas is null || !matriculas.Any())
                return NotFound("Nenhuma matrícula encontrada");

            return Ok(matriculas);
        }

        [HttpGet("api/matricula/obter-por-aluno/{idAluno}")]
        public IActionResult ObterPorAluno(int idAluno)
        {
            var matriculas = _matriculaService.ObterPorAluno(idAluno);

            if (matriculas is null || !matriculas.Any())
                return NotFound("Nenhuma matrícula encontrada para este aluno");

            return Ok(matriculas);
        }

        [HttpPost("api/matricula/adicionar")]
        public IActionResult Adicionar(NovaMatriculaRequest novaMatriculaRequest)
        {
            var matricula = new Matricula(
                novaMatriculaRequest.idAluno,
                novaMatriculaRequest.idCurso,
                novaMatriculaRequest.dataMatricula,
                novaMatriculaRequest.ativa
            );

            _matriculaService.Adicionar(matricula);

            return Ok("Matrícula adicionada com sucesso");
        }

        [HttpPut("api/matricula/atualizar")]
        public IActionResult Atualizar(AtualizarMatriculaRequest atualizarMatriculaRequest)
        {
            var matricula = new Matricula(
                atualizarMatriculaRequest.idAluno,
                atualizarMatriculaRequest.idCurso,
                atualizarMatriculaRequest.dataMatricula,
                atualizarMatriculaRequest.ativa
            );

            _matriculaService.Atualizar(matricula);

            return Ok("Matrícula atualizada com sucesso");
        }

        [HttpDelete("api/matricula/remover/{idAluno}/{idCurso}")]
        public IActionResult Remover(int idAluno, int idCurso)
        {
            _matriculaService.Deletar(idAluno, idCurso);

            return NoContent();
        }
    }
}
