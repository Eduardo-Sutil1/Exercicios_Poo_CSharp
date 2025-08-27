using System;

namespace Heranca
{
    // Classe base (superclasse)
    public class Animal
    {
        public string Nome { get; set; }

        public void Comer()
        {
            Console.WriteLine($"{Nome} está comendo.");
        }
    }
}