using Concessionaria.App.Base;
using Concessionaria.App.Models;
using Concessionaria.Domain;
using Concessionaria.Service.Base;
using Concessionaria.Service.Validators;
using ConcessionariaEntity = Concessionaria.Domain.Concessionaria;

namespace Concessionaria.App.Cadastros
{
    public partial class CadastroCarro : CadastroBase
    {
        private readonly IBaseService<Carro> _carroService;
        private readonly IBaseService<Marca> _marcaService;
        private readonly IBaseService<ConcessionariaEntity> _concessionariaService;
        private List<Marca> _marcas = new();
        private List<ConcessionariaEntity> _concessionarias = new();

        public CadastroCarro(
            IBaseService<Carro> carroService,
            IBaseService<Marca> marcaService,
            IBaseService<ConcessionariaEntity> concessionariaService)
        {
            _carroService = carroService;
            _marcaService = marcaService;
            _concessionariaService = concessionariaService;
            InitializeComponent();
            CarregaCombos();
            ReiniciaCampos();
        }

        private void CarregaCombos()
        {
            _marcas = _marcaService.ReadAll<Marca>().OrderBy(m => m.Nome).ToList();
            cboMarca.DataSource = null;
            cboMarca.DisplayMember = nameof(Marca.Nome);
            cboMarca.ValueMember = nameof(Marca.Id);
            cboMarca.DataSource = _marcas;
            cboMarca.SelectedIndex = -1;

            _concessionarias = _concessionariaService.ReadAll<ConcessionariaEntity>().OrderBy(c => c.Nome).ToList();
            cboConcessionaria.DataSource = null;
            cboConcessionaria.DisplayMember = nameof(ConcessionariaEntity.Nome);
            cboConcessionaria.ValueMember = nameof(ConcessionariaEntity.Id);
            cboConcessionaria.DataSource = _concessionarias;
            cboConcessionaria.SelectedIndex = -1;
        }

        private void ReiniciaCampos()
        {
            cboMarca.SelectedIndex = -1;
            cboConcessionaria.SelectedIndex = -1;
            nudAno.Value = Math.Clamp(DateTime.Now.Year, (int)nudAno.Minimum, (int)nudAno.Maximum);
            nudPreco.Value = 50000;
            chkDisponivel.Checked = true;
        }

        private void PreencheObjeto(Carro carro)
        {
            var marca = cboMarca.SelectedItem as Marca;
            var concessionaria = cboConcessionaria.SelectedItem as ConcessionariaEntity;

            carro.Marca = marca!;
            carro.MarcaId = marca?.Id ?? 0;
            carro.Concessionaria = concessionaria!;
            carro.ConcessionariaId = concessionaria?.Id ?? 0;
            carro.Modelo = txtModelo.Text.Trim();
            carro.Ano = (int)nudAno.Value;
            carro.Cor = txtCor.Text.Trim();
            carro.Preco = nudPreco.Value;
            carro.Disponivel = chkDisponivel.Checked;
        }

        protected override void Novo()
        {
            base.Novo();
            CarregaCombos();
            ReiniciaCampos();
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var carro = _carroService.ReadById<Carro>(Convert.ToInt32(txtId.Text));
                    var original = (carro.Marca, carro.MarcaId, carro.Concessionaria, carro.ConcessionariaId,
                        carro.Modelo, carro.Ano, carro.Cor, carro.Preco, carro.Disponivel);
                    try
                    {
                        PreencheObjeto(carro);
                        _carroService.Update<Carro, Carro, CarroValidator>(carro);
                    }
                    catch
                    {
                        (carro.Marca, carro.MarcaId, carro.Concessionaria, carro.ConcessionariaId,
                            carro.Modelo, carro.Ano, carro.Cor, carro.Preco, carro.Disponivel) = original;
                        throw;
                    }
                }
                else
                {
                    var carro = new Carro();
                    PreencheObjeto(carro);
                    _carroService.Create<Carro, Carro, CarroValidator>(carro);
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
                _carroService.Delete(id);
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            _marcaService.ReadAll<Marca>().ToList();
            _concessionariaService.ReadAll<ConcessionariaEntity>().ToList();

            dataGridViewConsulta.DataSource = _carroService.ReadAll<CarroViewModel>()
                .OrderBy(c => c.Modelo)
                .ToList();

            dataGridViewConsulta.Preencher(nameof(CarroViewModel.Modelo));
            dataGridViewConsulta.Titulo(nameof(CarroViewModel.NomeMarca), "Marca");
            dataGridViewConsulta.Titulo(nameof(CarroViewModel.NomeConcessionaria), "Concessionária");
            dataGridViewConsulta.Titulo(nameof(CarroViewModel.Preco), "Preço");
            dataGridViewConsulta.Titulo(nameof(CarroViewModel.Disponivel), "Disponível");
            dataGridViewConsulta.Formato(nameof(CarroViewModel.Preco), "C2");
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var carro = _carroService.ReadById<Carro>(Convert.ToInt32(row.Cells["Id"].Value));
            CarregaCombos();

            txtId.Text = carro.Id.ToString();
            txtModelo.Text = carro.Modelo;
            txtCor.Text = carro.Cor;
            cboMarca.SelectedItem = _marcas.FirstOrDefault(m => m.Id == carro.MarcaId);
            cboConcessionaria.SelectedItem = _concessionarias.FirstOrDefault(c => c.Id == carro.ConcessionariaId);
            nudAno.Value = Math.Clamp(carro.Ano, (int)nudAno.Minimum, (int)nudAno.Maximum);
            nudPreco.Value = Math.Clamp(carro.Preco, nudPreco.Minimum, nudPreco.Maximum);
            chkDisponivel.Checked = carro.Disponivel;
        }
    }
}
