using ReaLTaiizor.Forms;
using System.ComponentModel.Design.Serialization;
using System.Security.Cryptography.Pkcs;


namespace Book_LucasAlves
{
    public partial class Form1 : MaterialForm
    {
        public Form1()
        {
            InitializeComponent();
            btnImprmir.Enabled = false;
        }
        Livro l1, l2, l3;
        double somaValores;
        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (l1 == null)
            {
                l1 = new Livro(int.Parse(txtCodigo.Text));
                l1.setNome(txtNome.Text);
                l1.setPreco(double.Parse(txtPreco.Text));
                btnImprmir.Enabled = true;

                txtNome.Clear();
                txtPreco.Clear();
                txtCodigo.Clear();

                 somaValores = l1.getPreco();

            }
            else if (l2 == null)
            {
                l2 = new Livro(int.Parse(txtCodigo.Text), txtNome.Text);
                l1.setPreco(double.Parse(txtPreco.Text));

                txtNome.Clear();
                txtPreco.Clear();
                txtCodigo.Clear();
                somaValores += l2.getPreco();
            }
            else if (l3 == null)
            {
                l3 = new Livro(int.Parse(txtCodigo.Text), txtNome.Text, double.Parse(txtPreco.Text));

                txtNome.Clear();
                txtPreco.Clear();
                txtCodigo.Clear();
                somaValores += l3.getPreco();
            }
            

        }
  
        private void btnImprmir_Click(object sender, EventArgs e)
        {if (l2 == null & l3 == null)
            {
                MessageBox.Show(l1.Imprimir() + somaValores);
            } else if (l3 == null) {
                MessageBox.Show(l1.Imprimir() + l2.Imprimir() + somaValores);
            }
            else { 
            MessageBox.Show(l1.Imprimir() + l2.Imprimir() + l3.Imprimir()+ somaValores);
            }
        }
    }
}
