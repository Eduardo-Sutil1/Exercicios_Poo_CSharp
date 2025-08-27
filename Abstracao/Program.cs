using System;

namespace Abstracao
{
    class Program
    {
        static void Main(string[] args)
        {
            Gerente gerente = new Gerente()
            {
                Nome = "Alice",
                Salario = 8000
            };

            Programador programador = new Programador()
            {
                Nome = "Bob",
                Salario = 5000
            };

            gerente.MostrarDados();
            Console.WriteLine();
            programador.MostrarDados();
        }
    }
}