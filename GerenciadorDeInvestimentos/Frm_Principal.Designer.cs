namespace GerenciadorDeInvestimentos
{
    partial class Frm_Principal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            Configuracoes_Tab = new TabPage();
            abaConfiguracoes = new GerenciadorDeInvestimentos.TabelasDeApoio.AbaConfiguracoes();
            Consolidados_Tab = new TabPage();
            abaConsolidados = new GerenciadorDeInvestimentos.Consolidados.AbaConsolidados();
            Tickers_Tab = new TabPage();
            abaTickers = new GerenciadorDeInvestimentos.Tickers.AbaTickers();
            MinhaPosicao_Tab = new TabPage();
            abaMinhaPosicao = new GerenciadorDeInvestimentos.MinhaPosicao.AbaMinhaPosicao();
            Notas_Tab = new TabPage();
            abaNotaCorretagem = new GerenciadorDeInvestimentos.NotaDeCorretagem.AbaNotaCorretagem();
            Rebalanceamento_Tab = new TabPage();
            abaRebalanceamento = new GerenciadorDeInvestimentos.Rebalanceamento.AbaRebalanceamento();
            tabControl1.SuspendLayout();
            Configuracoes_Tab.SuspendLayout();
            Consolidados_Tab.SuspendLayout();
            Tickers_Tab.SuspendLayout();
            MinhaPosicao_Tab.SuspendLayout();
            Notas_Tab.SuspendLayout();
            Rebalanceamento_Tab.SuspendLayout();
            SuspendLayout();
            //
            // tabControl1
            //
            tabControl1.Controls.Add(Configuracoes_Tab);
            tabControl1.Controls.Add(Consolidados_Tab);
            tabControl1.Controls.Add(Tickers_Tab);
            tabControl1.Controls.Add(MinhaPosicao_Tab);
            tabControl1.Controls.Add(Rebalanceamento_Tab);
            tabControl1.Controls.Add(Notas_Tab);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.Size = new Size(1480, 555);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;
            //
            // Configuracoes_Tab
            //
            Configuracoes_Tab.Controls.Add(abaConfiguracoes);
            Configuracoes_Tab.Font = new Font("Arial", 11F);
            Configuracoes_Tab.Location = new Point(4, 24);
            Configuracoes_Tab.Name = "Configuracoes_Tab";
            Configuracoes_Tab.Padding = new Padding(3);
            Configuracoes_Tab.Size = new Size(1472, 527);
            Configuracoes_Tab.TabIndex = 0;
            Configuracoes_Tab.Text = "Configurações";
            Configuracoes_Tab.UseVisualStyleBackColor = true;
            //
            // abaConfiguracoes
            //
            abaConfiguracoes.Dock = DockStyle.Fill;
            abaConfiguracoes.Location = new Point(3, 3);
            abaConfiguracoes.Name = "abaConfiguracoes";
            abaConfiguracoes.Size = new Size(1466, 521);
            abaConfiguracoes.TabIndex = 0;
            //
            // Consolidados_Tab
            //
            Consolidados_Tab.Controls.Add(abaConsolidados);
            Consolidados_Tab.Font = new Font("Arial", 11F);
            Consolidados_Tab.Location = new Point(4, 24);
            Consolidados_Tab.Name = "Consolidados_Tab";
            Consolidados_Tab.Padding = new Padding(3);
            Consolidados_Tab.Size = new Size(1472, 527);
            Consolidados_Tab.TabIndex = 5;
            Consolidados_Tab.Text = "Consolidados";
            Consolidados_Tab.UseVisualStyleBackColor = true;
            //
            // abaConsolidados
            //
            abaConsolidados.Dock = DockStyle.Fill;
            abaConsolidados.Location = new Point(3, 3);
            abaConsolidados.Name = "abaConsolidados";
            abaConsolidados.Size = new Size(1466, 521);
            abaConsolidados.TabIndex = 0;
            //
            // Tickers_Tab
            //
            Tickers_Tab.Controls.Add(abaTickers);
            Tickers_Tab.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Tickers_Tab.Location = new Point(4, 24);
            Tickers_Tab.Name = "Tickers_Tab";
            Tickers_Tab.Padding = new Padding(3);
            Tickers_Tab.Size = new Size(1472, 527);
            Tickers_Tab.TabIndex = 1;
            Tickers_Tab.Text = "Tickers";
            Tickers_Tab.UseVisualStyleBackColor = true;
            //
            // abaTickers
            //
            abaTickers.Dock = DockStyle.Fill;
            abaTickers.Location = new Point(3, 3);
            abaTickers.Name = "abaTickers";
            abaTickers.Size = new Size(1466, 521);
            abaTickers.TabIndex = 0;
            //
            // MinhaPosicao_Tab
            //
            MinhaPosicao_Tab.Controls.Add(abaMinhaPosicao);
            MinhaPosicao_Tab.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinhaPosicao_Tab.Location = new Point(4, 24);
            MinhaPosicao_Tab.Name = "MinhaPosicao_Tab";
            MinhaPosicao_Tab.Padding = new Padding(3);
            MinhaPosicao_Tab.Size = new Size(1472, 527);
            MinhaPosicao_Tab.TabIndex = 2;
            MinhaPosicao_Tab.Text = "Minha posição";
            MinhaPosicao_Tab.UseVisualStyleBackColor = true;
            //
            // abaMinhaPosicao
            //
            abaMinhaPosicao.Dock = DockStyle.Fill;
            abaMinhaPosicao.Location = new Point(3, 3);
            abaMinhaPosicao.Name = "abaMinhaPosicao";
            abaMinhaPosicao.Size = new Size(1466, 521);
            abaMinhaPosicao.TabIndex = 0;
            //
            // Notas_Tab
            //
            Notas_Tab.Controls.Add(abaNotaCorretagem);
            Notas_Tab.Font = new Font("Arial", 11F);
            Notas_Tab.Location = new Point(4, 24);
            Notas_Tab.Name = "Notas_Tab";
            Notas_Tab.Padding = new Padding(3);
            Notas_Tab.Size = new Size(1472, 527);
            Notas_Tab.TabIndex = 4;
            Notas_Tab.Text = "Nota de Corretagem";
            Notas_Tab.UseVisualStyleBackColor = true;
            //
            // abaNotaCorretagem
            //
            abaNotaCorretagem.Dock = DockStyle.Fill;
            abaNotaCorretagem.Location = new Point(3, 3);
            abaNotaCorretagem.Name = "abaNotaCorretagem";
            abaNotaCorretagem.Size = new Size(1466, 521);
            abaNotaCorretagem.TabIndex = 0;
            //
            // Rebalanceamento_Tab
            //
            Rebalanceamento_Tab.Controls.Add(abaRebalanceamento);
            Rebalanceamento_Tab.Font = new Font("Arial", 11F);
            Rebalanceamento_Tab.Location = new Point(4, 24);
            Rebalanceamento_Tab.Name = "Rebalanceamento_Tab";
            Rebalanceamento_Tab.Padding = new Padding(3);
            Rebalanceamento_Tab.Size = new Size(1472, 527);
            Rebalanceamento_Tab.TabIndex = 3;
            Rebalanceamento_Tab.Text = "Rebalanceamento";
            Rebalanceamento_Tab.UseVisualStyleBackColor = true;
            //
            // abaRebalanceamento
            //
            abaRebalanceamento.Dock = DockStyle.Fill;
            abaRebalanceamento.Location = new Point(3, 3);
            abaRebalanceamento.Name = "abaRebalanceamento";
            abaRebalanceamento.Size = new Size(1466, 521);
            abaRebalanceamento.TabIndex = 0;
            //
            // Frm_Principal
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1480, 555);
            Controls.Add(tabControl1);
            Name = "Frm_Principal";
            FormClosing += Frm_Principal_FormClosing;
            tabControl1.ResumeLayout(false);
            Configuracoes_Tab.ResumeLayout(false);
            Consolidados_Tab.ResumeLayout(false);
            Tickers_Tab.ResumeLayout(false);
            MinhaPosicao_Tab.ResumeLayout(false);
            Notas_Tab.ResumeLayout(false);
            Rebalanceamento_Tab.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage Configuracoes_Tab;
        private GerenciadorDeInvestimentos.TabelasDeApoio.AbaConfiguracoes abaConfiguracoes;
        private TabPage Consolidados_Tab;
        private GerenciadorDeInvestimentos.Consolidados.AbaConsolidados abaConsolidados;
        private TabPage Tickers_Tab;
        private GerenciadorDeInvestimentos.Tickers.AbaTickers abaTickers;
        private TabPage MinhaPosicao_Tab;
        private GerenciadorDeInvestimentos.MinhaPosicao.AbaMinhaPosicao abaMinhaPosicao;
        private TabPage Notas_Tab;
        private GerenciadorDeInvestimentos.NotaDeCorretagem.AbaNotaCorretagem abaNotaCorretagem;
        private TabPage Rebalanceamento_Tab;
        private GerenciadorDeInvestimentos.Rebalanceamento.AbaRebalanceamento abaRebalanceamento;
    }
}
