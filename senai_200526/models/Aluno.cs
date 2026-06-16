using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace senai_200526.models
{
    public class Aluno
    {
        public class Aluno : Pessoa
    {
        public double NotaFinal { get; set; }

        public override void Apresentar() {
            Console.WriteLine($"Me chamo {Nome}, tenho {Idade} anos e sou um aluno de nota {NotaFinal}");
        }
    }
    }
}