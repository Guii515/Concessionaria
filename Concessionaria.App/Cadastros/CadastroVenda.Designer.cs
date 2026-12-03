namespace Concessionaria.App.Cadastros
{
    partial class CadastroVenda
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtId = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboCliente = new ReaLTaiizor.Controls.MaterialComboBox();
            cboVendedor = new ReaLTaiizor.Controls.MaterialComboBox();
            cboCarro = new ReaLTaiizor.Controls.MaterialComboBox();
            cboFormaPagamento = new ReaLTaiizor.Controls.MaterialComboBox();
            lblDataVenda = new ReaLTaiizor.Controls.MaterialLabel();
            dtpDataVenda = new DateTimePicker();
            lblValor = new ReaLTaiizor.Controls.MaterialLabel();
            nudValor = new NumericUpDown();
            lblResumo = new ReaLTaiizor.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)nudValor).BeginInit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();

            tabPageCadastro.Controls.Add(lblResumo);
            tabPageCadastro.Controls.Add(nudValor);
            tabPageCadastro.Controls.Add(lblValor);
            tabPageCadastro.Controls.Add(dtpDataVenda);
            tabPageCadastro.Controls.Add(lblDataVenda);
            tabPageCadastro.Controls.Add(cboFormaPagamento);
            tabPageCadastro.Controls.Add(cboCarro);
            tabPageCadastro.Controls.Add(cboVendedor);
            tabPageCadastro.Controls.Add(cboCliente);
            tabPageCadastro.Controls.Add(txtId);

            txtId.Hint = "Id";
            txtId.Location = new Point(18, 16);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(76, 48);
            txtId.TabIndex = 1;
            txtId.TabStop = false;

            cboCliente.AutoResize = false;
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.FormattingEnabled = true;
            cboCliente.Hint = "Cliente";
            cboCliente.Location = new Point(104, 16);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(226, 49);
            cboCliente.TabIndex = 2;

            cboVendedor.AutoResize = false;
            cboVendedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVendedor.FormattingEnabled = true;
            cboVendedor.Hint = "Vendedor";
            cboVendedor.Location = new Point(340, 16);
            cboVendedor.Name = "cboVendedor";
            cboVendedor.Size = new Size(228, 49);
            cboVendedor.TabIndex = 3;
            cboVendedor.SelectedIndexChanged += cboVendedor_SelectedIndexChanged;

            cboCarro.AutoResize = false;
            cboCarro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCarro.FormattingEnabled = true;
            cboCarro.Hint = "Veículo";
            cboCarro.Location = new Point(18, 76);
            cboCarro.Name = "cboCarro";
            cboCarro.Size = new Size(550, 49);
            cboCarro.TabIndex = 4;
            cboCarro.SelectedIndexChanged += cboCarro_SelectedIndexChanged;

            cboFormaPagamento.AutoResize = false;
            cboFormaPagamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFormaPagamento.FormattingEnabled = true;
            cboFormaPagamento.Hint = "Forma de pagamento";
            cboFormaPagamento.Location = new Point(18, 136);
            cboFormaPagamento.Name = "cboFormaPagamento";
            cboFormaPagamento.Size = new Size(220, 49);
            cboFormaPagamento.TabIndex = 5;

            lblDataVenda.AutoSize = true;
            lblDataVenda.Location = new Point(250, 136);
            lblDataVenda.Name = "lblDataVenda";
            lblDataVenda.Text = "Data da venda";

            dtpDataVenda.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpDataVenda.Format = DateTimePickerFormat.Custom;
            dtpDataVenda.Location = new Point(250, 160);
            dtpDataVenda.Name = "dtpDataVenda";
            dtpDataVenda.Size = new Size(150, 23);
            dtpDataVenda.TabIndex = 6;

            lblValor.AutoSize = true;
            lblValor.Location = new Point(412, 136);
            lblValor.Name = "lblValor";
            lblValor.Text = "Valor (R$)";

            nudValor.DecimalPlaces = 2;
            nudValor.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudValor.Location = new Point(412, 160);
            nudValor.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudValor.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudValor.Name = "nudValor";
            nudValor.Size = new Size(156, 23);
            nudValor.TabIndex = 7;
            nudValor.ThousandsSeparator = true;
            nudValor.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudValor.ValueChanged += nudValor_ValueChanged;

            lblResumo.AutoSize = true;
            lblResumo.Location = new Point(18, 206);
            lblResumo.Name = "lblResumo";
            lblResumo.Text = "Selecione um veículo disponível para ver os detalhes da venda";

            Name = "CadastroVenda";
            Text = "Venda de Veículos";
            ((System.ComponentModel.ISupportInitialize)nudValor).EndInit();
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtId = null!;
        private ReaLTaiizor.Controls.MaterialComboBox cboCliente = null!;
        private ReaLTaiizor.Controls.MaterialComboBox cboVendedor = null!;
        private ReaLTaiizor.Controls.MaterialComboBox cboCarro = null!;
        private ReaLTaiizor.Controls.MaterialComboBox cboFormaPagamento = null!;
        private ReaLTaiizor.Controls.MaterialLabel lblDataVenda = null!;
        private DateTimePicker dtpDataVenda = null!;
        private ReaLTaiizor.Controls.MaterialLabel lblValor = null!;
        private NumericUpDown nudValor = null!;
        private ReaLTaiizor.Controls.MaterialLabel lblResumo = null!;
    }
}
