using System;

class ItemEstoque
    {
        private string nome;
        private int quantidade;

        public ItemEstoque(string nome, int quantidadeInicial)
        {
            this.nome = nome;
            this.quantidade = quantidadeInicial;
        }

        public bool Retirar(int quantidadeARetirar)
        {
            if (quantidadeARetirar <= quantidade && quantidadeARetirar > 0)
            {
                quantidade -= quantidadeARetirar;
                return true;
            }
            else
            {
                return false;
            }
        }

        public void ExibirDados()
        {
            Console.WriteLine($"Item: {nome}, Quantidade: {quantidade}");
        }
    }
    
class CanetaAzul 
{
    static void Main()
    {
        ItemEstoque canetaAzul = new ItemEstoque("Caneta Azul", 50);

        bool sucesso = canetaAzul.Retirar(10);

        if (sucesso)
        {
            Console.WriteLine("Retirada realizada com sucesso.");
        }
        else
        {
            Console.WriteLine("Não foi possível realizar a retirada. Estoque insuficiente.");
        }

    canetaAzul.ExibirDados();
    }
}