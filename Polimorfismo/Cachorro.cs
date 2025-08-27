using System;


namespace Polimorfismo
{
    public class Cachorro : Animal
    {
        public override void EmitirSom() // Sobrescrita (override)
        {
            Console.WriteLine($"{Nome} diz: Au Au!");
        }
    }
}