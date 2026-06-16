using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace senai_200526.models
{
    public class Pessoa
    {
         public class Pessoa
    {
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }

        public virtual void Apresentar() {
            Console.WriteLine($"Olá, me chamo {Nome}, tenho {Idade} anos");
        }
    }
    }
}