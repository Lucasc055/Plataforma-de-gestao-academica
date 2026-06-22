using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Janela_Principal
{
    internal class ClasseTarefa
    {

        public class Tarefa
        {
            public int Id { get; set; }
            public string Titulo { get; set; }
            public string? Descricao { get; set; }
            public DateTime DataInicio { get; set; }
            public DateTime DataTerm { get; set; }
            public double Peso { get; set; }
        }

    }
}
