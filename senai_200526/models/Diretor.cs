using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace senai_200526.models
{
    public class Diretor
    {
            public class Diretor : Professor
    {
         public override void Apresentar() {
            Console.WriteLine($"Me chamo {Nome}, tenho {Idade} anos e sou um diretor, meu salário é de {Salario}");
        }
    }
    }
}