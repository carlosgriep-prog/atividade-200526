using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace senai_200526.models
{
    public class Professor
    {
           public class Professor : Pessoas
    {
        public double Salario { get; set; }

        public override void Apresentar() {
            Console.WriteLine($"Me chamo {Nome}, tenho {Idade} anos e sou um professor, meu salário é de {Salario}");
        }
    }
    }
}