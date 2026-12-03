using Concessionaria.App.Base;
using Concessionaria.Service.Base;
using Concessionaria.Service.Validators;
using ConcessionariaEntity = Concessionaria.Domain.Concessionaria;

namespace Concessionaria.App.Cadastros
{
    public partial class CadastroConcessionaria : CadastroBase
    {
        private readonly IBaseService<ConcessionariaEntity> _concessionariaService;

        public CadastroConcessionaria(IBaseService<ConcessionariaEntity> concessionariaService)
        {
            _concessionariaService = concessionariaService;
            InitializeComponent();
        }

        private void PreencheObjeto(ConcessionariaEntity concessionaria)
        {
            concessionaria.Nome = txtNome.Text.Trim();
            concessionaria.CNPJ = txtCnpj.Text.Trim();
            concessionaria.Endereco = txtEndereco.Text.Trim();
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var concessionaria = _concessionariaService.ReadById<ConcessionariaEntity>(Convert.ToInt32(txtId.Text));
                    var original = (concessionaria.Nome, concessionaria.CNPJ, concessionaria.Endereco);
                    try
                    {
                        PreencheObjeto(concessionaria);
                        _concessionariaService.Update<ConcessionariaEntity, ConcessionariaEntity, ConcessionariaValidator>(concessionaria);
                    }
                    catch
                    {
                        (concessionaria.Nome, concessionaria.CNPJ, concessionaria.Endereco) = original;
                        throw;
                    }
                }
                else
                {
                    var concessionaria = new ConcessionariaEntity();
                    PreencheObjeto(concessionaria);
                    _concessionariaService.Create<ConcessionariaEntity, ConcessionariaEntity, ConcessionariaValidator>(concessionaria);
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
                _concessionariaService.Delete(id);
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            dataGridViewConsulta.DataSource = _concessionariaService.ReadAll<ConcessionariaEntity>()
                .OrderBy(c => c.Nome)
                .ToList();

            dataGridViewConsulta.Preencher(nameof(ConcessionariaEntity.Nome));
            dataGridViewConsulta.Titulo(nameof(ConcessionariaEntity.Endereco), "Endereço");
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var concessionaria = _concessionariaService.ReadById<ConcessionariaEntity>(Convert.ToInt32(row.Cells["Id"].Value));
            txtId.Text = concessionaria.Id.ToString();
            txtNome.Text = concessionaria.Nome;
            txtCnpj.Text = concessionaria.CNPJ;
            txtEndereco.Text = concessionaria.Endereco;
        }
    }
}
