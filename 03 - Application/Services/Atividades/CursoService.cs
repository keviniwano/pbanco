using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces.Atividade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03___Application.Services.Atividades
{
    public class CursoService : ICursoService
    {
        private readonly ICursoRepository _cursoRepo;

        public CursoService(ICursoRepository cursoRepo)
        {
            _cursoRepo = cursoRepo;
        }

        public void Criar(Curso curso) => _cursoRepo.Adicionar(curso);
        public void Atualizar(Curso curso) => _cursoRepo.Atualizar(curso);
        public void Remover(int idCurso) => _cursoRepo.Remover(idCurso);
        public IEnumerable<Curso> ListarTodos() => _cursoRepo.ObterTodos();
    }
}
