using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Janela_Principal.ClasseAluno;

namespace Janela_Principal
{
    internal class Classegrupo
    {
        public class Grupo
        {
            public int Id { get; set; }
            public string Nome { get; set; }
            public List<Aluno> Alunos { get; set; } = new List<Aluno>();
        }

    }
}
