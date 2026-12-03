namespace Concessionaria.App.Cadastros
{
    partial class CadastroConcessionaria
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
            txtCnpj = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtEndereco = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();

            tabPageCadastro.Controls.Add(txtEndereco);
            tabPageCadastro.Controls.Add(txtCnpj);
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(txtId);

            txtId.Hint = "Id";
            txtId.Location = new Point(18, 18);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(80, 48);
            txtId.TabIndex = 1;
            txtId.TabStop = false;

            txtNome.Hint = "Nome da concessionária";
            txtNome.Location = new Point(108, 18);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(460, 48);
            txtNome.TabIndex = 2;

            txtCnpj.Hint = "CNPJ";
            txtCnpj.Location = new Point(18, 78);
            txtCnpj.Name = "txtCnpj";
            txtCnpj.Size = new Size(220, 48);
            txtCnpj.TabIndex = 3;

            txtEndereco.Hint = "Endereço";
            txtEndereco.Location = new Point(248, 78);
            txtEndereco.Name = "txtEndereco";
            txtEndereco.Size = new Size(320, 48);
            txtEndereco.TabIndex = 4;

            Name = "CadastroConcessionaria";
            Text = "Cadastro de Concessionárias";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtId = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCnpj = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEndereco = null!;
    }
}
