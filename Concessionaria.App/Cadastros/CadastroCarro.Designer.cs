namespace Concessionaria.App.Cadastros
{
    partial class CadastroCarro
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
            txtModelo = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtCor = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboMarca = new ReaLTaiizor.Controls.MaterialComboBox();
            cboConcessionaria = new ReaLTaiizor.Controls.MaterialComboBox();
            lblAno = new ReaLTaiizor.Controls.MaterialLabel();
            nudAno = new NumericUpDown();
            lblPreco = new ReaLTaiizor.Controls.MaterialLabel();
            nudPreco = new NumericUpDown();
            chkDisponivel = new ReaLTaiizor.Controls.MaterialCheckBox();
            ((System.ComponentModel.ISupportInitialize)nudAno).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPreco).BeginInit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();

            tabPageCadastro.Controls.Add(chkDisponivel);
            tabPageCadastro.Controls.Add(nudPreco);
            tabPageCadastro.Controls.Add(lblPreco);
            tabPageCadastro.Controls.Add(nudAno);
            tabPageCadastro.Controls.Add(lblAno);
            tabPageCadastro.Controls.Add(cboConcessionaria);
            tabPageCadastro.Controls.Add(cboMarca);
            tabPageCadastro.Controls.Add(txtCor);
            tabPageCadastro.Controls.Add(txtModelo);
            tabPageCadastro.Controls.Add(txtId);

            txtId.Hint = "Id";
            txtId.Location = new Point(18, 16);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(76, 48);
            txtId.TabIndex = 1;
            txtId.TabStop = false;

            txtModelo.Hint = "Modelo";
            txtModelo.Location = new Point(104, 16);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(280, 48);
            txtModelo.TabIndex = 2;

            txtCor.Hint = "Cor";
            txtCor.Location = new Point(394, 16);
            txtCor.Name = "txtCor";
            txtCor.Size = new Size(174, 48);
            txtCor.TabIndex = 3;

            cboMarca.AutoResize = false;
            cboMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMarca.FormattingEnabled = true;
            cboMarca.Hint = "Marca";
            cboMarca.Location = new Point(18, 76);
            cboMarca.Name = "cboMarca";
            cboMarca.Size = new Size(268, 49);
            cboMarca.TabIndex = 4;

            cboConcessionaria.AutoResize = false;
            cboConcessionaria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboConcessionaria.FormattingEnabled = true;
            cboConcessionaria.Hint = "Concessionária";
            cboConcessionaria.Location = new Point(298, 76);
            cboConcessionaria.Name = "cboConcessionaria";
            cboConcessionaria.Size = new Size(270, 49);
            cboConcessionaria.TabIndex = 5;

            lblAno.AutoSize = true;
            lblAno.Location = new Point(18, 140);
            lblAno.Name = "lblAno";
            lblAno.Text = "Ano";

            nudAno.Location = new Point(18, 162);
            nudAno.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudAno.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
            nudAno.Name = "nudAno";
            nudAno.Size = new Size(110, 23);
            nudAno.TabIndex = 6;
            nudAno.Value = new decimal(new int[] { 2026, 0, 0, 0 });

            lblPreco.AutoSize = true;
            lblPreco.Location = new Point(148, 140);
            lblPreco.Name = "lblPreco";
            lblPreco.Text = "Preço (R$)";

            nudPreco.DecimalPlaces = 2;
            nudPreco.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudPreco.Location = new Point(148, 162);
            nudPreco.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudPreco.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPreco.Name = "nudPreco";
            nudPreco.Size = new Size(160, 23);
            nudPreco.TabIndex = 7;
            nudPreco.ThousandsSeparator = true;
            nudPreco.Value = new decimal(new int[] { 50000, 0, 0, 0 });

            chkDisponivel.AutoSize = true;
            chkDisponivel.Checked = true;
            chkDisponivel.Location = new Point(332, 152);
            chkDisponivel.Name = "chkDisponivel";
            chkDisponivel.TabIndex = 8;
            chkDisponivel.Text = "Disponível para venda";

            Name = "CadastroCarro";
            Text = "Cadastro de Carros";
            ((System.ComponentModel.ISupportInitialize)nudAno).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPreco).EndInit();
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtId = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtModelo = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCor = null!;
        private ReaLTaiizor.Controls.MaterialComboBox cboMarca = null!;
        private ReaLTaiizor.Controls.MaterialComboBox cboConcessionaria = null!;
        private ReaLTaiizor.Controls.MaterialLabel lblAno = null!;
        private NumericUpDown nudAno = null!;
        private ReaLTaiizor.Controls.MaterialLabel lblPreco = null!;
        private NumericUpDown nudPreco = null!;
        private ReaLTaiizor.Controls.MaterialCheckBox chkDisponivel = null!;
    }
}
