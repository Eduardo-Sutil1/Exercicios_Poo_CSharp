using System;


namespace Polimorfismo
{
    public class Gato : Animal
    {
        public override void EmitirSom() // Sobrescrita (override)
        {
            Console.WriteLine($"{Nome} diz: Miau!");
        }
    }
}