using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace senai_200526.models4
{
    public class Arqueiro
    {
           public class Arqueiro : Personagens
    {
        public void Atacar() {
            Ataque = 20;
            int quantidadeflexa = 100;

            Vida = 50;

            Console.WriteLine($"{Nome} tem {quantidadeflexa} de flechas sobrando, Ataca o Dragão, dando {Ataque} de Dano!");
            quantidadeflexa--;
            Console.WriteLine($"{Nome} tem {quantidadeflexa} de flechas restando!");
        }
    }
    }
}