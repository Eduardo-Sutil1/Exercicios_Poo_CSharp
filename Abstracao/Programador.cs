using System;

namespace Abstracao
{
    class Programador : Funcionario
    {
        public override double CalcularBonus()
        {
            return Salario * 0.1; // 10% de bônus
        }
    }
}