namespace Concessionaria.App.Cadastros
{
    partial class CadastroCliente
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
            txtEndereco = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();

            tabPageCadastro.Controls.Add(txtEndereco);
            tabPageCadastro.Controls.Add(txtEmail);
            tabPageCadastro.Controls.Add(txtTelefone);
            tabPageCadastro.Controls.Add(txtCpf);
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(txtId);

            txtId.Hint = "Id";
            txtId.Location = new Point(18, 18);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(80, 48);
            txtId.TabIndex = 1;
            txtId.TabStop = false;

            txtNome.Hint = "Nome completo";
            txtNome.Location = new Point(108, 18);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(460, 48);
            txtNome.TabIndex = 2;

            txtCpf.Hint = "CPF";
            txtCpf.Location = new Point(18, 78);
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(180, 48);
            txtCpf.TabIndex = 3;

            txtTelefone.Hint = "Telefone";
            txtTelefone.Location = new Point(208, 78);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(170, 48);
            txtTelefone.TabIndex = 4;

            txtEmail.Hint = "E-mail";
            txtEmail.Location = new Point(388, 78);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(180, 48);
            txtEmail.TabIndex = 5;

            txtEndereco.Hint = "Endereço";
            txtEndereco.Location = new Point(18, 138);
            txtEndereco.Name = "txtEndereco";
            txtEndereco.Size = new Size(550, 48);
            txtEndereco.TabIndex = 6;

            Name = "CadastroCliente";
            Text = "Cadastro de Clientes";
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
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEndereco = null!;
    }
}
