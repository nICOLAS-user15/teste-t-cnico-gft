using System;

class Pessoa
{
    protected string nome;

    public Pessoa(string nome)
    {
        this.nome = nome;
    }

    public virtual void Saudacao()
    {
        Console.Write($"Olá, sou {nome}");
    }
}

class Cliente : Pessoa
{
    private int numeroFidelidade;

    public Cliente(string nome, int numeroFidelidade) : base(nome)
    {
        this.numeroFidelidade = numeroFidelidade;
    }

    public override void Saudacao()
    {
        base.Saudacao();
        Console.WriteLine($", cliente número {numeroFidelidade}.");
    }   
}

class Program
{
    static void Main()
    {
        Cliente cliente = new Cliente("Clara", 1234);
        cliente.Saudacao();
    }
}