using Projeto.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Interfaces.Atividade
{
    public interface IMatriculaService
    {
        void MatricularAluno(int idAluno, int idCurso);
        void CancelarMatricula(int idAluno, int idCurso);
        IEnumerable<Matricula> ListarMatriculasAluno(int idAluno);
    }
}
