using System;

namespace Abstracao
{
    abstract class Funcionario
    {
        public string Nome { get; set; }
        public double Salario { get; set; }

        public abstract double CalcularBonus(); // método sem implementação

        public void MostrarDados()
        {
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Salário: R${Salario}");
            Console.WriteLine($"Bônus: R${CalcularBonus()}");
        }
    }
}