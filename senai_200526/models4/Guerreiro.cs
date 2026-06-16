using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace senai_200526.models4
{
    public class Guerreiro
    {
          public class Guerreiro : Personagens
    {
        public void Atacar() {
       Ataque = 5;
       double Espada = 12.20;
       double danoplayer = Ataque + Espada;

       Vida = 10;
int danodragão = 11;

double resultado = Math.Clamp(Vida - danodragão, 0, int.MaxValue);

Console.WriteLine($"{Nome} atacou dragão, {danoplayer} de dano! Dragão Sobrevive e ataca {Nome}! Player está com {Vida} de vida e leva {danodragão} de dano, {Nome} fica com {resultado} de vida, Player cai");
        }
    }
    }
}