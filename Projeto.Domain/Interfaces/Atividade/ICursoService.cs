using Projeto.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Interfaces.Atividade
{
    public interface ICursoService
    {
        void Criar(Curso curso);
        void Atualizar(Curso curso);
        void Remover(int idCurso);
        IEnumerable<Curso> ListarTodos();
    }
}
