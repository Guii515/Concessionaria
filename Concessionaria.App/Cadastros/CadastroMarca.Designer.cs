namespace Concessionaria.App.Cadastros
{
    partial class CadastroMarca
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
            txtPaisOrigem = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();

            tabPageCadastro.Controls.Add(txtPaisOrigem);
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(txtId);

            txtId.Hint = "Id";
            txtId.Location = new Point(18, 18);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(80, 48);
            txtId.TabIndex = 1;
            txtId.TabStop = false;

            txtNome.Hint = "Nome da marca";
            txtNome.Location = new Point(108, 18);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(460, 48);
            txtNome.TabIndex = 2;

            txtPaisOrigem.Hint = "País de origem";
            txtPaisOrigem.Location = new Point(18, 78);
            txtPaisOrigem.Name = "txtPaisOrigem";
            txtPaisOrigem.Size = new Size(550, 48);
            txtPaisOrigem.TabIndex = 3;

            Name = "CadastroMarca";
            Text = "Cadastro de Marcas";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtId = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtPaisOrigem = null!;
    }
}
