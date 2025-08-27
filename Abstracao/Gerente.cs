using System;

namespace Abstracao
{
    class Gerente : Funcionario
    {
        public override double CalcularBonus()
        {
            return Salario * 0.2; // 20% de bônus
        }
    }
}