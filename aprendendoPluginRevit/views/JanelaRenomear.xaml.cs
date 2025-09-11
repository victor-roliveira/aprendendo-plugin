using System.Windows;

namespace aprendendoPluginRevit.views
{
    public partial class JanelaRenomeador : Window
    {
        // Propriedades públicas para guardar os valores que o usuário digitou.
        // O comando principal do Revit vai ler estas propriedades.
        public string Prefixo { get; private set; }
        public int NumeroInicial { get; private set; }

        public JanelaRenomeador()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            // Validação: Tenta converter o texto do número inicial para um inteiro.
            if (int.TryParse(txtNumeroInicial.Text, out int numeroInicial))
            {
                // Se a conversão for bem-sucedida, guarda os valores nas propriedades.
                this.Prefixo = txtPrefixo.Text;
                this.NumeroInicial = numeroInicial;

                // Define o resultado da janela como "OK" (true) e a fecha.
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                // Se a conversão falhar, mostra um erro ao usuário.
                MessageBox.Show("Por favor, insira um número válido para o valor inicial.", "Erro de Entrada");
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            // Define o resultado da janela como "Cancelar" (false) e a fecha.
            this.DialogResult = false;
            this.Close();
        }
    }
}
