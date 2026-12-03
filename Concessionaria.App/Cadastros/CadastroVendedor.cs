using Concessionaria.App.Base;
using Concessionaria.App.Models;
using Concessionaria.Domain;
using Concessionaria.Service.Base;
using Concessionaria.Service.Validators;
using ConcessionariaEntity = Concessionaria.Domain.Concessionaria;

namespace Concessionaria.App.Cadastros
{
    public partial class CadastroVendedor : CadastroBase
    {
        private readonly IBaseService<Vendedor> _vendedorService;
        private readonly IBaseService<ConcessionariaEntity> _concessionariaService;
        private List<ConcessionariaEntity> _concessionarias = new();

        public CadastroVendedor(
            IBaseService<Vendedor> vendedorService,
            IBaseService<ConcessionariaEntity> concessionariaService)
        {
            _vendedorService = vendedorService;
            _concessionariaService = concessionariaService;
            InitializeComponent();
            CarregaConcessionarias();
            ReiniciaCampos();
        }

        private void CarregaConcessionarias()
        {
            _concessionarias = _concessionariaService.ReadAll<ConcessionariaEntity>()
                .OrderBy(c => c.Nome)
                .ToList();

            cboConcessionaria.DataSource = null;
            cboConcessionaria.DisplayMember = nameof(ConcessionariaEntity.Nome);
            cboConcessionaria.ValueMember = nameof(ConcessionariaEntity.Id);
            cboConcessionaria.DataSource = _concessionarias;
            cboConcessionaria.SelectedIndex = -1;
        }

        private void ReiniciaCampos()
        {
            cboConcessionaria.SelectedIndex = -1;
            nudComissao.Value = 5;
        }

        private void PreencheObjeto(Vendedor vendedor)
        {
            var concessionaria = cboConcessionaria.SelectedItem as ConcessionariaEntity;

            vendedor.Nome = txtNome.Text.Trim();
            vendedor.CPF = txtCpf.Text.Trim();
            vendedor.Telefone = txtTelefone.Text.Trim();
            vendedor.Email = txtEmail.Text.Trim();
            vendedor.Comissao = nudComissao.Value;
            vendedor.Concessionaria = concessionaria!;
            vendedor.ConcessionariaId = concessionaria?.Id ?? 0;
        }

        protected override void Novo()
        {
            base.Novo();
            CarregaConcessionarias();
            ReiniciaCampos();
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var vendedor = _vendedorService.ReadById<Vendedor>(Convert.ToInt32(txtId.Text));
                    var original = (vendedor.Nome, vendedor.CPF, vendedor.Telefone, vendedor.Email,
                        vendedor.Comissao, vendedor.Concessionaria, vendedor.ConcessionariaId);
                    try
                    {
                        PreencheObjeto(vendedor);
                        _vendedorService.Update<Vendedor, Vendedor, VendedorValidator>(vendedor);
                    }
                    catch
                    {
                        (vendedor.Nome, vendedor.CPF, vendedor.Telefone, vendedor.Email,
                            vendedor.Comissao, vendedor.Concessionaria, vendedor.ConcessionariaId) = original;
                        throw;
                    }
                }
                else
                {
                    var vendedor = new Vendedor();
                    PreencheObjeto(vendedor);
                    _vendedorService.Create<Vendedor, Vendedor, VendedorValidator>(vendedor);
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
                _vendedorService.Delete(id);
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            _concessionariaService.ReadAll<ConcessionariaEntity>().ToList();

            dataGridViewConsulta.DataSource = _vendedorService.ReadAll<VendedorViewModel>()
                .OrderBy(v => v.Nome)
                .ToList();

            dataGridViewConsulta.Preencher(nameof(VendedorViewModel.Nome));
            dataGridViewConsulta.Titulo(nameof(VendedorViewModel.Email), "E-mail");
            dataGridViewConsulta.Titulo(nameof(VendedorViewModel.Comissao), "Comissão (%)");
            dataGridViewConsulta.Titulo(nameof(VendedorViewModel.NomeConcessionaria), "Concessionária");
            dataGridViewConsulta.Formato(nameof(VendedorViewModel.Comissao), "N2");
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var vendedor = _vendedorService.ReadById<Vendedor>(Convert.ToInt32(row.Cells["Id"].Value));
            CarregaConcessionarias();

            txtId.Text = vendedor.Id.ToString();
            txtNome.Text = vendedor.Nome;
            txtCpf.Text = vendedor.CPF;
            txtTelefone.Text = vendedor.Telefone;
            txtEmail.Text = vendedor.Email;
            nudComissao.Value = Math.Clamp(vendedor.Comissao, nudComissao.Minimum, nudComissao.Maximum);
            cboConcessionaria.SelectedItem = _concessionarias.FirstOrDefault(c => c.Id == vendedor.ConcessionariaId);
        }
    }
}
