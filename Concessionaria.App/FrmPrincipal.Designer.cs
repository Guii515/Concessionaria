namespace Concessionaria.App
{
    partial class FrmPrincipal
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
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            marcaToolStripMenuItem = new ToolStripMenuItem();
            concessionariaToolStripMenuItem = new ToolStripMenuItem();
            carroToolStripMenuItem = new ToolStripMenuItem();
            clienteToolStripMenuItem = new ToolStripMenuItem();
            vendedorToolStripMenuItem = new ToolStripMenuItem();
            vendasToolStripMenuItem = new ToolStripMenuItem();
            vendaToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();

            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, vendasToolStripMenuItem });
            menuStrip1.Location = new Point(3, 64);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(794, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";

            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                marcaToolStripMenuItem,
                concessionariaToolStripMenuItem,
                carroToolStripMenuItem,
                clienteToolStripMenuItem,
                vendedorToolStripMenuItem
            });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(71, 20);
            cadastrosToolStripMenuItem.Text = "Cadastros";

            marcaToolStripMenuItem.Name = "marcaToolStripMenuItem";
            marcaToolStripMenuItem.Size = new Size(180, 22);
            marcaToolStripMenuItem.Text = "Marca";
            marcaToolStripMenuItem.Click += marcaToolStripMenuItem_Click;

            concessionariaToolStripMenuItem.Name = "concessionariaToolStripMenuItem";
            concessionariaToolStripMenuItem.Size = new Size(180, 22);
            concessionariaToolStripMenuItem.Text = "Concessionária";
            concessionariaToolStripMenuItem.Click += concessionariaToolStripMenuItem_Click;

            carroToolStripMenuItem.Name = "carroToolStripMenuItem";
            carroToolStripMenuItem.Size = new Size(180, 22);
            carroToolStripMenuItem.Text = "Carro";
            carroToolStripMenuItem.Click += carroToolStripMenuItem_Click;

            clienteToolStripMenuItem.Name = "clienteToolStripMenuItem";
            clienteToolStripMenuItem.Size = new Size(180, 22);
            clienteToolStripMenuItem.Text = "Cliente";
            clienteToolStripMenuItem.Click += clienteToolStripMenuItem_Click;

            vendedorToolStripMenuItem.Name = "vendedorToolStripMenuItem";
            vendedorToolStripMenuItem.Size = new Size(180, 22);
            vendedorToolStripMenuItem.Text = "Vendedor";
            vendedorToolStripMenuItem.Click += vendedorToolStripMenuItem_Click;

            vendasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { vendaToolStripMenuItem });
            vendasToolStripMenuItem.Name = "vendasToolStripMenuItem";
            vendasToolStripMenuItem.Size = new Size(56, 20);
            vendasToolStripMenuItem.Text = "Vendas";

            vendaToolStripMenuItem.Name = "vendaToolStripMenuItem";
            vendaToolStripMenuItem.Size = new Size(180, 22);
            vendaToolStripMenuItem.Text = "Registrar Venda";
            vendaToolStripMenuItem.Click += vendaToolStripMenuItem_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FrmPrincipal";
            Text = "Sistema de Gerenciamento de Concessionária";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1 = null!;
        private ToolStripMenuItem cadastrosToolStripMenuItem = null!;
        private ToolStripMenuItem marcaToolStripMenuItem = null!;
        private ToolStripMenuItem concessionariaToolStripMenuItem = null!;
        private ToolStripMenuItem carroToolStripMenuItem = null!;
        private ToolStripMenuItem clienteToolStripMenuItem = null!;
        private ToolStripMenuItem vendedorToolStripMenuItem = null!;
        private ToolStripMenuItem vendasToolStripMenuItem = null!;
        private ToolStripMenuItem vendaToolStripMenuItem = null!;
    }
}
