using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Entidades
{
    public class Curso
    {
        public Curso(int idCurso, string nome, string nomeCoordenador, bool ativo)
        {
            this.idCurso = idCurso;
            this.nome = nome;
            this.nomeCoordenador = nomeCoordenador;
            this.ativo = ativo;
        }

        public int idCurso { get; private set; }
        public string nome { get; private set; }
        public string nomeCoordenador { get; private set; }
        public bool ativo { get; private set; }
    }
}

