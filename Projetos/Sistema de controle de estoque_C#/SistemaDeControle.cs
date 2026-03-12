using System;
using System.Collections.Generic;

public class Produto
{
    public string Nome { get; set; }
    public int Quantidade { get; set; }
    public DateTime DataValidade { get; set; }
    
    public Produto(string nome, int quantidade, DateTime dataValidade)
    {
        Nome = nome;
        Quantidade = quantidade;
        DataValidade = dataValidade;
    }
}

public class Estoque
{
    private Dictionary<string, Produto> produtos;

    public Estoque()
    {
        produtos = new Dictionary<string, Produto>();
    }

    public void AdicionarProduto(string nome, int quantidade, DateTime dataValidade)
    {
        if (produtos.ContainsKey(nome))
        {
            produtos[nome].Quantidade += quantidade;
        }
        else
        {
            produtos.Add(nome, new Produto(nome, quantidade, dataValidade));
        }
    }

    public void RemoverProduto(string nome, int quantidade)
    {
        if (produtos.TryGetValue(nome, out Produto produto))
        {
            if (produto.Quantidade >= quantidade)
            {
                produto.Quantidade -= quantidade;
                if (produto.Quantidade == 0)
                {
                    produtos.Remove(nome);
                }
            }
            else
            {
                throw new Exception("Quantidade insuficiente do produto " + nome);
            }
        }
        else
        {
            throw new Exception("Produto " + nome + " não encontrado");
        }
    }

    public void ListarProdutos()
    {
        foreach (var produto in produtos)
        {
            Console.WriteLine("Nome: " + produto.Value.Nome);
            Console.WriteLine("Quantidade: " + produto.Value.Quantidade);
            Console.WriteLine("Data de validade: " + produto.Value.DataValidade.ToString());
            Console.WriteLine();
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Estoque estoque = new Estoque();

        estoque.AdicionarProduto("Coca-Cola", 100, DateTime.Now.AddDays(30));
        estoque.AdicionarProduto("Bola de futebol", 5, DateTime.Now.AddDays(90));
        estoque.ListarProdutos();

        estoque.RemoverProduto("Coca-Cola", 20);
        estoque.ListarProdutos();
    }
}