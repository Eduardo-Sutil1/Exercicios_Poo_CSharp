using System;

namespace Heranca
{
    public class Gato : Animal // Classe derivada (Subclasse)
    {
        public void Miar()
        {
            Console.WriteLine($"{Nome} está miando: Miau!");
        }
    }
}