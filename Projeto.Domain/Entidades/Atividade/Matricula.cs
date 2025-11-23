using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Entidades
{
    public class Matricula
    {
        public Matricula(int idAluno, int idCurso, DateTime dataMatricula, bool ativa)
        {
            this.idAluno = idAluno;
            this.idCurso = idCurso;
            this.dataMatricula = dataMatricula;
            this.ativa = ativa;
        }

        public int idAluno { get; private set; }
        public int idCurso { get; private set; }
        public DateTime dataMatricula { get; private set; }
        public bool ativa { get; private set; }
    }
}
