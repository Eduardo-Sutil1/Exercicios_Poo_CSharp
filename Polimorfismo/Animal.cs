using System;


namespace Polimorfismo
{
    public class Animal
    {
        public string Nome { get; set; }

        public virtual void EmitirSom() // Método virtual que pode ser sobrescrito
        {
            Console.WriteLine("O animal emite um som.");
        }

    }
}