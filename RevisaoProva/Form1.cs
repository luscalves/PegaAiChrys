using ReaLTaiizor.Forms;

namespace RevisaoProva
{
    public partial class Form1 : MaterialForm
    {
        public Form1()
        {
            InitializeComponent();
            btnImprimir.Enabled = false;
        }
        Produto p1, p2;
        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (p1 == null)
                {
                    p1 = new Produto();
                    p1.setNome(txtProduto.Text);
                    p1.setPreco(int.Parse(txtPreco.Text));
                    p1.setQuantidade(int.Parse(txtQuantidade.Text));

                    txtProduto.Clear();
                    txtPreco.Clear();
                    txtQuantidade.Clear();

                    btnImprimir.Enabled = true;
                }
                else if (p2 == null)
                {
                    p2 = new Produto(txtProduto.Text, int.Parse(txtQuantidade.Text), float.Parse(txtPreco.Text));

                    txtProduto.Clear();
                    txtPreco.Clear();
                    txtQuantidade.Clear();

                    btnImprimir.Enabled = true;
                }
                else { MessageBox.Show("Todos os produtos ja foram cadastrados", "ERRO"); }
            }
            catch
            {
                MessageBox.Show("insira valores válidos amigão :D", "ERRO");
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (p2 == null) {
                MessageBox.Show(p1.imprimirProdutos());
            } else
            {
                MessageBox.Show(p1.imprimirProdutos() + "\n\n" + p2.imprimirProdutos());
            }
        }
    }
}
