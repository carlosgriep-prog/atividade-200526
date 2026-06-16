using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace senai_200526.models2
{
    public class Gerente
    {
          public class Gerente : Funcionarios
    {
        public override void Bonus() {
        double bonus = 0.20;
        double add = Salario * bonus;
        double total = Salario + add;

        Console.WriteLine($"Olá, me chamo {Nome}, recebo {Salario}, sou gerente e ganhei um bonus de {add}, no total meu salário ficou {total}");
     }  
    } 
    }
}