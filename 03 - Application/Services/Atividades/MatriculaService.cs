using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces.Atividade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03___Application.Services.Atividades
{
    public class MatriculaService : IMatriculaService
    {
        private readonly IMatriculaRepository _matriculaRepo;
        private readonly ICursoRepository _cursoRepo;

        public MatriculaService(IMatriculaRepository matriculaRepo, ICursoRepository cursoRepo)
        {
            _matriculaRepo = matriculaRepo;
            _cursoRepo = cursoRepo;
        }

        public void MatricularAluno(int idAluno, int idCurso)
        {
            var curso = _cursoRepo.ObterPorId(idCurso);
            if (curso == null)
                throw new Exception("Curso não encontrado.");

            if (!curso.Ativo)
                throw new Exception("Não é possível matricular em um curso inativo.");

            var matriculaExistente = _matriculaRepo.ObterPorAlunoECurso(idAluno, idCurso);
            if (matriculaExistente != null)
                throw new Exception("Aluno já está matriculado neste curso.");

            var novaMatricula = new Matricula
            {
                IdAluno = idAluno,
                IdCurso = idCurso,
                DataMatricula = DateTime.Now,
                Ativa = true
            };

            _matriculaRepo.Adicionar(novaMatricula);
        }

        public void CancelarMatricula(int idAluno, int idCurso)
        {
            var matricula = _matriculaRepo.ObterPorAlunoECurso(idAluno, idCurso);
            if (matricula == null)
                throw new Exception("Matrícula não encontrada.");

            matricula.Ativa = false;
            _matriculaRepo.Atualizar(matricula);
        }

        public IEnumerable<Matricula> ListarMatriculasAluno(int idAluno) =>
            _matriculaRepo.ObterPorAluno(idAluno);
    }
}
