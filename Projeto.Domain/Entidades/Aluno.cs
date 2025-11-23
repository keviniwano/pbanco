using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Entidades
{
    public class Aluno
    {
        private string idAluno1;

        public Aluno(int idAluno, string cpf, string nome, string matricula, string email)
        {
            this.idAluno = idAluno;
            this.cpf = cpf;
            this.nome = nome;
            this.matricula = matricula;
            this.email = email;
        }

        public Aluno(string idAluno1, string nome, string cpf, string matricula, string email)
        {
            this.idAluno1 = idAluno1;
            this.nome = nome;
            this.cpf = cpf;
            this.matricula = matricula;
            this.email = email;
        }

        public int idAluno { get; private set; }
        public string cpf { get; private set; }
        public string nome { get; private set; }
        public string matricula { get; private set; }
        public string email { get; private set; }

    }
    public static class AlunoFactory
    {
        public static Aluno NovoAluno(string pNome, string pCpf, string pMatricula, string pEmail)
        {
            return new Aluno(0, pNome, pCpf, pMatricula, pEmail);
        }
        
        public static Aluno AlunoExistente(int pidAluno, string pnome, string pCpf, string pmatricula, string pemail)
        {
            return new Aluno(pidAluno, pnome, pCpf, pmatricula, pemail);
        }
    }
}
