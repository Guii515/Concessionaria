namespace Concessionaria.App.Cadastros
{
    partial class CadastroVendedor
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
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtCpf = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtTelefone = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtEmail = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboConcessionaria = new ReaLTaiizor.Controls.MaterialComboBox();
            lblComissao = new ReaLTaiizor.Controls.MaterialLabel();
            nudComissao = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudComissao).BeginInit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();

            tabPageCadastro.Controls.Add(nudComissao);
            tabPageCadastro.Controls.Add(lblComissao);
            tabPageCadastro.Controls.Add(cboConcessionaria);
            tabPageCadastro.Controls.Add(txtEmail);
            tabPageCadastro.Controls.Add(txtTelefone);
            tabPageCadastro.Controls.Add(txtCpf);
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(txtId);

            txtId.Hint = "Id";
            txtId.Location = new Point(18, 16);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(80, 48);
            txtId.TabIndex = 1;
            txtId.TabStop = false;

            txtNome.Hint = "Nome do vendedor";
            txtNome.Location = new Point(108, 16);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(460, 48);
            txtNome.TabIndex = 2;

            txtCpf.Hint = "CPF";
            txtCpf.Location = new Point(18, 76);
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(180, 48);
            txtCpf.TabIndex = 3;

            txtTelefone.Hint = "Telefone";
            txtTelefone.Location = new Point(208, 76);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(170, 48);
            txtTelefone.TabIndex = 4;

            txtEmail.Hint = "E-mail";
            txtEmail.Location = new Point(388, 76);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(180, 48);
            txtEmail.TabIndex = 5;

            cboConcessionaria.AutoResize = false;
            cboConcessionaria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboConcessionaria.FormattingEnabled = true;
            cboConcessionaria.Hint = "Concessionária";
            cboConcessionaria.Location = new Point(18, 136);
            cboConcessionaria.Name = "cboConcessionaria";
            cboConcessionaria.Size = new Size(360, 49);
            cboConcessionaria.TabIndex = 6;

            lblComissao.AutoSize = true;
            lblComissao.Location = new Point(392, 136);
            lblComissao.Name = "lblComissao";
            lblComissao.Text = "Comissão (%)";

            nudComissao.DecimalPlaces = 2;
            nudComissao.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudComissao.Location = new Point(392, 160);
            nudComissao.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudComissao.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudComissao.Name = "nudComissao";
            nudComissao.Size = new Size(176, 23);
            nudComissao.TabIndex = 7;
            nudComissao.Value = new decimal(new int[] { 5, 0, 0, 0 });

            Name = "CadastroVendedor";
            Text = "Cadastro de Vendedores";
            ((System.ComponentModel.ISupportInitialize)nudComissao).EndInit();
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtId = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCpf = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtTelefone = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEmail = null!;
        private ReaLTaiizor.Controls.MaterialComboBox cboConcessionaria = null!;
        private ReaLTaiizor.Controls.MaterialLabel lblComissao = null!;
        private NumericUpDown nudComissao = null!;
    }
}
