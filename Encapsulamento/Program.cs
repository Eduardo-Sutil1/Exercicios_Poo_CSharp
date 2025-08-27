using System;

namespace Encapsulamento
{
    class Program
    {
        static void Main(string[] args)
        {
            Produto celular = new Produto();

            // Tentando definir um preço válido
            celular.Preco = 1500.50;
            Console.WriteLine($"Preço definido: R${celular.Preco.ToString("F2")}");

            // Tentando definir um preço inválido
            celular.Preco = -100; //Isso será bloqueado pela propriedade
        }
    }
}