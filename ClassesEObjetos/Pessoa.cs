using System;


namespace ClassesEObjetos
{
    public class Pessoa  // Atributos (ou propriedades públicas simples)
    {
        public string Nome;
        public int Idade;

        public void Apresentar()  // Método para apresentar a pessoa (comportamento)
        {
            Console.WriteLine($"Olá! Meu nome é {Nome} e tenho {Idade} anos.");
        }
    }
}