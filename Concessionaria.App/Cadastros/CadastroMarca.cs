using Concessionaria.App.Base;
using Concessionaria.Domain;
using Concessionaria.Service.Base;
using Concessionaria.Service.Validators;

namespace Concessionaria.App.Cadastros
{
    public partial class CadastroMarca : CadastroBase
    {
        private readonly IBaseService<Marca> _marcaService;

        public CadastroMarca(IBaseService<Marca> marcaService)
        {
            _marcaService = marcaService;
            InitializeComponent();
        }

        private void PreencheObjeto(Marca marca)
        {
            marca.Nome = txtNome.Text.Trim();
            marca.PaisOrigem = txtPaisOrigem.Text.Trim();
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var marca = _marcaService.ReadById<Marca>(Convert.ToInt32(txtId.Text));
                    var original = (marca.Nome, marca.PaisOrigem);
                    try
                    {
                        PreencheObjeto(marca);
                        _marcaService.Update<Marca, Marca, MarcaValidator>(marca);
                    }
                    catch
                    {
                        (marca.Nome, marca.PaisOrigem) = original;
                        throw;
                    }
                }
                else
                {
                    var marca = new Marca();
                    PreencheObjeto(marca);
                    _marcaService.Create<Marca, Marca, MarcaValidator>(marca);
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
                _marcaService.Delete(id);
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            dataGridViewConsulta.DataSource = _marcaService.ReadAll<Marca>()
                .OrderBy(m => m.Nome)
                .ToList();

            dataGridViewConsulta.Preencher(nameof(Marca.Nome));
            dataGridViewConsulta.Titulo(nameof(Marca.PaisOrigem), "País de origem");
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var marca = _marcaService.ReadById<Marca>(Convert.ToInt32(row.Cells["Id"].Value));
            txtId.Text = marca.Id.ToString();
            txtNome.Text = marca.Nome;
            txtPaisOrigem.Text = marca.PaisOrigem;
        }
    }
}
