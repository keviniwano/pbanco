using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces.Atividade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Data.Repositorios.Atividade
{
    public class MatriculaRepository : IMatriculaRepository
    {
        public void Adicionar(Matricula matricula)
        {
            throw new NotImplementedException();
        }

        public void Atualizar(Matricula matricula)
        {
            throw new NotImplementedException();
        }

        public void Deletar(int idAluno, int idCurso)
        {
            throw new NotImplementedException();
        }

        public Matricula ObterPorAlunoECurso(int idAluno, int idCurso)
        {
            throw new NotImplementedException();
        }

        public List<Matricula> ObterPorAluno(int idAluno)
        {
            throw new NotImplementedException();
        }

        public List<Matricula> ObterTodas()
        {
            throw new NotImplementedException();
        }
    }
}
