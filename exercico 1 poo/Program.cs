using exercico_1_poo.Modelo;

using static System.Console;

namespace Teste
{
    public class Program
    {
        static void Main(string[] args)
        {
            string nome;
            float preco;

            WriteLine("Informe o nome do produto:");
            nome = ReadLine();

            WriteLine("Informe o preço do produto:");
            preco = float.Parse(ReadLine());

            Produto p = new Produto(preco);
            Produto p2 = p;

            WriteLine($"Nome: {p.Nome} | Preço: {p.Preco}");

            nome = ReadLine();
            preco = float.Parse(ReadLine());

            p.Preco = preco;
            p.Nome = nome;

            WriteLine($"Nome: {p.Nome} | Preço: {p.Preco}");
            WriteLine($"Nome: {p2.Nome} | Preço: {p2.Preco}");

        }
    }
}
