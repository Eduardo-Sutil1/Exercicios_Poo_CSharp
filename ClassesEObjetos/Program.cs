using System;

namespace ClassesEObjetos
{
    class Program
    {
        static void Main(string[] args)
        {
            Pessoa pessoa = new Pessoa(); // Instanciação do objeto pessoa

            Console.Write("Digite seu nome: ");
            pessoa.Nome = Console.ReadLine();

            Console.Write("Digite sua idade: ");
            pessoa.Idade = Convert.ToInt32(Console.ReadLine());

            pessoa.Apresentar(); // Utilizando o método (abstração)
        }
    } 
}