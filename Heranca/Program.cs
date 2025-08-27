using System;

namespace Heranca
{
    class Program
    {
        static void Main(string[] args)
        {
            Cachorro cachorro = new Cachorro();
            cachorro.Nome = "Rex";
            cachorro.Comer(); // herdado da classe Animal
            cachorro.Latir(); // específico da classe Cachorro

            Console.WriteLine();

            Gato gato = new Gato();
            gato.Nome = "Yoshi";
            gato.Comer();
            gato.Miar();
        }
    }
}