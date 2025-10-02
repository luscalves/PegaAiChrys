using System;

namespace RevisaoProva
{
    internal class Produto
    {
     
        private string nome;
        private int quantidade;
        private double preco; 

    
        public Produto()
        {
        }

    
        public Produto(string nome, int quantidade, double preco)
        {
            this.nome = nome;
            this.quantidade = quantidade;
            this.preco = preco;
        }

    
        public string getNome()
        {
            return nome;
        }

        public void setNome(string nome)
        {
            this.nome = nome;
        }

        public int getQuantidade()
        {
            return quantidade;
        }

        public void setQuantidade(int quantidade)
        {
            this.quantidade = quantidade;
        }

        public double getPreco()
        {
            return preco;
        }

        public void setPreco(double preco)
        {
            this.preco = preco;
        }

      
        public double CalculaDesconto()
        {
            double total = preco * quantidade;
            double desconto = 0;

            if (quantidade > 10 && quantidade <= 20)
            {
                desconto = 0.10; 
            }
            else if (quantidade > 20 && quantidade <= 50)
            {
                desconto = 0.20; 
            }
            else if (quantidade > 50)
            {
                desconto = 0.25; 
            }

            double totalComDesconto = total - (total * desconto);
            return totalComDesconto;
        }

        public string imprimirProdutos()
        {
            double totalComDesconto = CalculaDesconto();

            return $"Nome: {nome}\n" +
                   $"Quantidade: {quantidade}\n" +
                   $"Preço unitário: {preco:C2}\n" +
                   $"Total com desconto: {totalComDesconto:C2}";
        }
    }
}
