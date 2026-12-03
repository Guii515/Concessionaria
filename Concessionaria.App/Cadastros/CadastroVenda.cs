using Concessionaria.App.Base;
using Concessionaria.App.Models;
using Concessionaria.Domain;
using Concessionaria.Service.Base;
using Concessionaria.Service.Validators;
using ConcessionariaEntity = Concessionaria.Domain.Concessionaria;

namespace Concessionaria.App.Cadastros
{
    public partial class CadastroVenda : CadastroBase
    {
        private static readonly string[] _formasPagamento =
        {
            "À vista (Pix)",
            "Transferência bancária",
            "Financiamento",
            "Cartão de crédito",
            "Consórcio"
        };

        private readonly IBaseService<Venda> _vendaService;
        private readonly IBaseService<Carro> _carroService;
        private readonly IBaseService<Cliente> _clienteService;
        private readonly IBaseService<Vendedor> _vendedorService;
        private readonly IBaseService<Marca> _marcaService;
        private readonly IBaseService<ConcessionariaEntity> _concessionariaService;

        private List<Cliente> _clientes = new();
        private List<Vendedor> _vendedores = new();
        private List<OpcaoCarro> _carros = new();
        private int? _carroPreservadoId;
        private bool _carregando;

        private sealed record OpcaoCarro(Carro Carro, string Descricao)
        {
            public override string ToString() => Descricao;
        }

        public CadastroVenda(
            IBaseService<Venda> vendaService,
            IBaseService<Carro> carroService,
            IBaseService<Cliente> clienteService,
            IBaseService<Vendedor> vendedorService,
            IBaseService<Marca> marcaService,
            IBaseService<ConcessionariaEntity> concessionariaService)
        {
            _vendaService = vendaService;
            _carroService = carroService;
            _clienteService = clienteService;
            _vendedorService = vendedorService;
            _marcaService = marcaService;
            _concessionariaService = concessionariaService;

            InitializeComponent();
            cboFormaPagamento.Items.AddRange(_formasPagamento);
            CarregaCombos();
            ReiniciaCampos();
        }

        private Carro? CarroSelecionado => (cboCarro.SelectedItem as OpcaoCarro)?.Carro;

        private void CarregaRelacionados()
        {
            _marcaService.ReadAll<Marca>().ToList();
            _concessionariaService.ReadAll<ConcessionariaEntity>().ToList();
            _carroService.ReadAll<Carro>().ToList();
            _clienteService.ReadAll<Cliente>().ToList();
            _vendedorService.ReadAll<Vendedor>().ToList();
        }

        private void CarregaCombos()
        {
            CarregaRelacionados();

            _clientes = _clienteService.ReadAll<Cliente>().OrderBy(c => c.Nome).ToList();
            _vendedores = _vendedorService.ReadAll<Vendedor>().OrderBy(v => v.Nome).ToList();
            _carros = _carroService.ReadAll<Carro>()
                .Where(c => c.Disponivel || c.Id == _carroPreservadoId)
                .OrderBy(c => c.Modelo)
                .Select(c => new OpcaoCarro(
                    c,
                    $"{c.Marca?.Nome} {c.Modelo} ({c.Ano}) - {c.Cor} - {c.Preco:C2}"))
                .ToList();

            _carregando = true;

            cboCliente.DataSource = null;
            cboCliente.DisplayMember = nameof(Cliente.Nome);
            cboCliente.ValueMember = nameof(Cliente.Id);
            cboCliente.DataSource = _clientes;
            cboCliente.SelectedIndex = -1;

            cboVendedor.DataSource = null;
            cboVendedor.DisplayMember = nameof(Vendedor.Nome);
            cboVendedor.ValueMember = nameof(Vendedor.Id);
            cboVendedor.DataSource = _vendedores;
            cboVendedor.SelectedIndex = -1;

            cboCarro.DataSource = null;
            cboCarro.DisplayMember = nameof(OpcaoCarro.Descricao);
            cboCarro.DataSource = _carros;
            cboCarro.SelectedIndex = -1;

            _carregando = false;
            AtualizaResumo();
        }

        private void ReiniciaCampos()
        {
            cboCliente.SelectedIndex = -1;
            cboVendedor.SelectedIndex = -1;
            cboCarro.SelectedIndex = -1;
            cboFormaPagamento.SelectedIndex = -1;
            dtpDataVenda.Value = DateTime.Now;
            nudValor.Value = 1;
            AtualizaResumo();
        }

        private void AtualizaResumo()
        {
            var carro = CarroSelecionado;
            var vendedor = cboVendedor.SelectedItem as Vendedor;

            if (carro is null)
            {
                lblResumo.Text = "Selecione um veículo disponível para ver os detalhes da venda";
                return;
            }

            var comissao = vendedor is not null ? nudValor.Value * (vendedor.Comissao / 100m) : 0m;
            var infoVendedor = vendedor is not null
                ? $" | Comissão ({vendedor.Comissao:N1}%): {comissao:C2}"
                : string.Empty;

            lblResumo.Text = $"Concessionária: {carro.Concessionaria?.Nome}{infoVendedor}";
        }

        private void cboCarro_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_carregando)
                return;

            if (CarroSelecionado is Carro carro)
                nudValor.Value = Math.Clamp(carro.Preco, nudValor.Minimum, nudValor.Maximum);

            AtualizaResumo();
        }

        private void cboVendedor_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_carregando)
                AtualizaResumo();
        }

        private void nudValor_ValueChanged(object? sender, EventArgs e)
        {
            if (!_carregando)
                AtualizaResumo();
        }

        private void PreencheObjeto(Venda venda)
        {
            var carro = CarroSelecionado;
            var cliente = cboCliente.SelectedItem as Cliente;
            var vendedor = cboVendedor.SelectedItem as Vendedor;

            venda.Carro = carro!;
            venda.CarroId = carro?.Id ?? 0;
            venda.Cliente = cliente!;
            venda.ClienteId = cliente?.Id ?? 0;
            venda.Vendedor = vendedor!;
            venda.VendedorId = vendedor?.Id ?? 0;
            venda.DataVenda = dtpDataVenda.Value;
            venda.Valor = nudValor.Value;
            venda.FormaPagamento = cboFormaPagamento.SelectedItem?.ToString() ?? string.Empty;
        }

        protected override void Novo()
        {
            base.Novo();
            _carroPreservadoId = null;
            CarregaCombos();
            ReiniciaCampos();
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var venda = _vendaService.ReadById<Venda>(Convert.ToInt32(txtId.Text));
                    var carroAnteriorId = venda.CarroId;
                    var original = (venda.Carro, venda.CarroId, venda.Cliente, venda.ClienteId,
                        venda.Vendedor, venda.VendedorId, venda.DataVenda, venda.Valor, venda.FormaPagamento);
                    try
                    {
                        PreencheObjeto(venda);
                        _vendaService.Update<Venda, Venda, VendaValidator>(venda);

                        if (carroAnteriorId != venda.CarroId)
                        {
                            var anterior = _carroService.ReadById<Carro>(carroAnteriorId);
                            if (anterior is not null)
                            {
                                anterior.Disponivel = true;
                                _carroService.Update<Carro, Carro, CarroValidator>(anterior);
                            }

                            var novoCarro = _carroService.ReadById<Carro>(venda.CarroId);
                            if (novoCarro is not null)
                            {
                                novoCarro.Disponivel = false;
                                _carroService.Update<Carro, Carro, CarroValidator>(novoCarro);
                            }
                        }
                    }
                    catch
                    {
                        (venda.Carro, venda.CarroId, venda.Cliente, venda.ClienteId,
                            venda.Vendedor, venda.VendedorId, venda.DataVenda, venda.Valor, venda.FormaPagamento) = original;
                        throw;
                    }
                }
                else
                {
                    var venda = new Venda();
                    PreencheObjeto(venda);
                    _vendaService.Create<Venda, Venda, VendaValidator>(venda);

                    var carro = _carroService.ReadById<Carro>(venda.CarroId);
                    if (carro is not null)
                    {
                        carro.Disponivel = false;
                        _carroService.Update<Carro, Carro, CarroValidator>(carro);
                    }
                }

                _carroPreservadoId = null;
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
                var venda = _vendaService.ReadById<Venda>(id);
                var carroId = venda?.CarroId ?? 0;

                _vendaService.Delete(id);

                if (carroId > 0)
                {
                    var carro = _carroService.ReadById<Carro>(carroId);
                    if (carro is not null)
                    {
                        carro.Disponivel = true;
                        _carroService.Update<Carro, Carro, CarroValidator>(carro);
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            CarregaRelacionados();

            dataGridViewConsulta.DataSource = _vendaService.ReadAll<VendaViewModel>()
                .OrderByDescending(v => v.DataVenda)
                .ToList();

            dataGridViewConsulta.Preencher(nameof(VendaViewModel.Carro));
            dataGridViewConsulta.Titulo(nameof(VendaViewModel.NomeCliente), "Cliente");
            dataGridViewConsulta.Titulo(nameof(VendaViewModel.NomeVendedor), "Vendedor");
            dataGridViewConsulta.Titulo(nameof(VendaViewModel.DataVenda), "Data da venda");
            dataGridViewConsulta.Titulo(nameof(VendaViewModel.FormaPagamento), "Pagamento");
            dataGridViewConsulta.Formato(nameof(VendaViewModel.DataVenda), "dd/MM/yyyy HH:mm");
            dataGridViewConsulta.Formato(nameof(VendaViewModel.Valor), "C2");
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var venda = _vendaService.ReadById<Venda>(Convert.ToInt32(row.Cells["Id"].Value));
            _carroPreservadoId = venda.CarroId;
            CarregaCombos();

            _carregando = true;
            txtId.Text = venda.Id.ToString();
            cboCliente.SelectedItem = _clientes.FirstOrDefault(c => c.Id == venda.ClienteId);
            cboVendedor.SelectedItem = _vendedores.FirstOrDefault(v => v.Id == venda.VendedorId);
            cboCarro.SelectedItem = _carros.FirstOrDefault(c => c.Carro.Id == venda.CarroId);
            cboFormaPagamento.SelectedItem = venda.FormaPagamento;
            dtpDataVenda.Value = venda.DataVenda;
            nudValor.Value = Math.Clamp(venda.Valor, nudValor.Minimum, nudValor.Maximum);
            _carregando = false;

            AtualizaResumo();
        }
    }
}
