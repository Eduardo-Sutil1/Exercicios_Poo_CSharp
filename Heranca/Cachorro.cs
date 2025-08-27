using System;

namespace Heranca
{

    public class Cachorro : Animal // Classe derivada (subclasse)
    {
        public void Latir()
        {
            Console.WriteLine($"{Nome} está latindo: Au Au!");
        }
    }
}