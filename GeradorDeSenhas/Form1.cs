using System;
using System.Text;
using System.Windows.Forms;

namespace GeradorDeSenhas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            string caracteres = "";

            int comprimento = (int)numComprimento.Value;

            Random random = new Random();
            StringBuilder senha = new StringBuilder();

            switch (checkBox1.Checked) { 
                case true:
                    caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
                    for (int i = 0; i < comprimento; i++)
                    {
                        int indice = random.Next(caracteres.Length);
                        senha.Append(caracteres[indice]);
                    }

                    txtSenha.Text = senha.ToString();
                    break;
                case false:
                    caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
                    for (int i = 0; i < comprimento; i++)
                    {
                        int indice = random.Next(caracteres.Length);
                        senha.Append(caracteres[indice]);
                    }

                    txtSenha.Text = senha.ToString();
                    break;
            }

            switch (checkBox2.Checked)
            {
                case true:
                    caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz!@#$%^&*()";

                    for (int i = 0; i < comprimento; i++)
                    {
                        int indice = random.Next(caracteres.Length);
                        senha.Append(caracteres[indice]);
                    }

                    txtSenha.Text = senha.ToString();
                    break;
                case false:
                    caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

                    for (int i = 0; i < comprimento; i++)
                    {
                        int indice = random.Next(caracteres.Length);
                        senha.Append(caracteres[indice]);
                    }

                    txtSenha.Text = senha.ToString();
                    break;
            }

            switch(checkBox1.Checked && checkBox2.Checked)
            {
                case true:
                    caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()";
                    for (int i = 0; i < comprimento; i++)
                    {
                        int indice = random.Next(caracteres.Length);
                        senha.Append(caracteres[indice]);
                    }
                    txtSenha.Text = senha.ToString();
                    break;
            }
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(txtSenha.Text);

            MessageBox.Show("Senha copiada com Sucesso!");
        }
    }
}
