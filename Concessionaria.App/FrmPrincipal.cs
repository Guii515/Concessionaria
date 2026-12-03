using Concessionaria.App.Cadastros;
using Concessionaria.App.Infra;
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;

namespace Concessionaria.App
{
    public partial class FrmPrincipal : MaterialForm
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void AbrirCadastro<TCadastro>() where TCadastro : Form
        {
            var cadastro = ConfigureDI.ServiceProvider.GetService<TCadastro>();
            if (cadastro is null)
            {
                MessageBox.Show($"Não foi possível abrir {typeof(TCadastro).Name}.", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            cadastro.ShowDialog(this);
        }

        private void marcaToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            AbrirCadastro<CadastroMarca>();
        }

        private void concessionariaToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            AbrirCadastro<CadastroConcessionaria>();
        }

        private void carroToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            AbrirCadastro<CadastroCarro>();
        }

        private void clienteToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            AbrirCadastro<CadastroCliente>();
        }

        private void vendedorToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            AbrirCadastro<CadastroVendedor>();
        }

        private void vendaToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            AbrirCadastro<CadastroVenda>();
        }
    }
}
