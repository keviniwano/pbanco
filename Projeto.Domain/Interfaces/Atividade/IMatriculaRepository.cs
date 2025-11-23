using Projeto.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Interfaces.Atividade
{
    public interface IMatriculaRepository
    {
        public void Adicionar(Matricula matricula);
        public void Atualizar(Matricula matricula);
        public void Deletar(int idAluno, int idCurso);
        public Matricula ObterPorAlunoECurso(int idAluno, int idCurso);
        public List<Matricula> ObterPorAluno(int idAluno);
        public List<Matricula> ObterTodas();
    }
}
