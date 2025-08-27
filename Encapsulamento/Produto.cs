using System;

namespace Encapsulamento
{
    public class Produto
    {
        // Campo privado: Não pode ser acessado diretamente de fora da classe
        private double preco;

        // Propriedade pública: controla o acesso ao campo privado
        public double Preco
        {
            get { return preco; }
            set
            {
                if (value >= 0)
                {
                    preco = value;
                }
                else
                {
                    Console.WriteLine("Preço inválido! O valor não pode ser negativo.");
                }
            }
        }
    }
}