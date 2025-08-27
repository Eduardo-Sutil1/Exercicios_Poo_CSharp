using System;

namespace Polimorfismo
{
    class Program
    {
        static void Main(string[] args)
        {
            Animal cachorro = new Cachorro();
            cachorro.Nome = "Rex";

            Animal gato = new Gato();
            gato.Nome = "Yoshi";

            Cachorro tobe = new Cachorro();
            tobe.Nome = "Tobe";

            cachorro.EmitirSom();
            gato.EmitirSom();
            tobe.EmitirSom();
        }
    }
}