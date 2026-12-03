using Concessionaria.App.Base;
using Concessionaria.Domain;
using Concessionaria.Service.Base;
using Concessionaria.Service.Validators;

namespace Concessionaria.App.Cadastros
{
    public partial class CadastroCliente : CadastroBase
    {
        private readonly IBaseService<Cliente> _clienteService;

        public CadastroCliente(IBaseService<Cliente> clienteService)
        {
            _clienteService = clienteService;
            InitializeComponent();
        }

        private void PreencheObjeto(Cliente cliente)
        {
            cliente.Nome = txtNome.Text.Trim();
            cliente.CPF = txtCpf.Text.Trim();
            cliente.Telefone = txtTelefone.Text.Trim();
            cliente.Email = txtEmail.Text.Trim();
            cliente.Endereco = txtEndereco.Text.Trim();
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var cliente = _clienteService.ReadById<Cliente>(Convert.ToInt32(txtId.Text));
                    var original = (cliente.Nome, cliente.CPF, cliente.Telefone, cliente.Email, cliente.Endereco);
                    try
                    {
                        PreencheObjeto(cliente);
                        _clienteService.Update<Cliente, Cliente, ClienteValidator>(cliente);
                    }
                    catch
                    {
                        (cliente.Nome, cliente.CPF, cliente.Telefone, cliente.Email, cliente.Endereco) = original;
                        throw;
                    }
                }
                else
                {
                    var cliente = new Cliente();
                    PreencheObjeto(cliente);
                    _clienteService.Create<Cliente, Cliente, ClienteValidator>(cliente);
                }
                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        protected override void Deletar(int id)
        {
            try
            {
                _clienteService.Delete(id);
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            dataGridViewConsulta.DataSource = _clienteService.ReadAll<Cliente>()
                .OrderBy(c => c.Nome)
                .ToList();

            dataGridViewConsulta.Preencher(nameof(Cliente.Nome));
            dataGridViewConsulta.Titulo(nameof(Cliente.Email), "E-mail");
            dataGridViewConsulta.Titulo(nameof(Cliente.Endereco), "Endereço");
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var cliente = _clienteService.ReadById<Cliente>(Convert.ToInt32(row.Cells["Id"].Value));
            txtId.Text = cliente.Id.ToString();
            txtNome.Text = cliente.Nome;
            txtCpf.Text = cliente.CPF;
            txtTelefone.Text = cliente.Telefone;
            txtEmail.Text = cliente.Email;
            txtEndereco.Text = cliente.Endereco;
        }
    }
}
