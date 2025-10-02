using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book_LucasAlves
{
    internal class Livro
    {
        private int codigo;
        private string nome;
        private double preco; 


        public Livro(int codigo)
        {
            this.codigo = codigo;
        }
        public Livro(int codigo, string nome)
        {
            this.codigo = codigo;
            this.nome = nome;
        }
        
        public Livro(int codigo, string nome, double preco)
        {
            this.codigo = codigo;
            this.nome = nome;
            this.preco = preco;
        }
        public string getNome()
        {
            return nome;
        }

        public double getPreco()
        {
            return preco;  
        }

        public int getCodigo()
        {
            return codigo;
        }

        public void setCodigo(int codigo)
        {
            this.codigo = codigo;
        }
        public void setNome(string nome)
        {
            this.nome=nome;
        }
        public void setPreco(double preco)
        {
            this.preco = preco;
        }

        public string Imprimir()
        {
            return $"Titulo {nome}";
                   
        }
    }
}
