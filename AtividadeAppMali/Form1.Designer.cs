namespace AtividadeAppMali
{
    partial class frmmenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbltitulomenu = new System.Windows.Forms.Label();
            this.lblnomealuna = new System.Windows.Forms.Label();
            this.lblserie = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tsmiex1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsminegativo = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiex3 = new System.Windows.Forms.ToolStripMenuItem();
            this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbltitulomenu
            // 
            this.lbltitulomenu.AutoSize = true;
            this.lbltitulomenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitulomenu.Location = new System.Drawing.Point(195, 173);
            this.lbltitulomenu.Name = "lbltitulomenu";
            this.lbltitulomenu.Size = new System.Drawing.Size(405, 31);
            this.lbltitulomenu.TabIndex = 0;
            this.lbltitulomenu.Text = "Atividade - Vetores e Matrizes";
            // 
            // lblnomealuna
            // 
            this.lblnomealuna.AutoSize = true;
            this.lblnomealuna.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnomealuna.Location = new System.Drawing.Point(37, 340);
            this.lblnomealuna.Name = "lblnomealuna";
            this.lblnomealuna.Size = new System.Drawing.Size(238, 24);
            this.lblnomealuna.TabIndex = 1;
            this.lblnomealuna.Text = "Aluna: Maria Alice de Sillos";
            // 
            // lblserie
            // 
            this.lblserie.AutoSize = true;
            this.lblserie.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblserie.Location = new System.Drawing.Point(37, 377);
            this.lblserie.Name = "lblserie";
            this.lblserie.Size = new System.Drawing.Size(190, 24);
            this.lblserie.TabIndex = 2;
            this.lblserie.Text = "Turma: 1° DS - 4° Bim";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiex1,
            this.tsminegativo,
            this.tsmiex3,
            this.sairToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tsmiex1
            // 
            this.tsmiex1.Name = "tsmiex1";
            this.tsmiex1.Size = new System.Drawing.Size(138, 20);
            this.tsmiex1.Text = "Exercício 1 - Quadrado";
            this.tsmiex1.Click += new System.EventHandler(this.tsmiex1_Click);
            // 
            // tsminegativo
            // 
            this.tsminegativo.Name = "tsminegativo";
            this.tsminegativo.Size = new System.Drawing.Size(133, 20);
            this.tsminegativo.Text = "Exercício 2 - Negativo";
            this.tsminegativo.Click += new System.EventHandler(this.tsminegativo_Click);
            // 
            // tsmiex3
            // 
            this.tsmiex3.Name = "tsmiex3";
            this.tsmiex3.Size = new System.Drawing.Size(114, 20);
            this.tsmiex3.Text = "Exercício 3 - Cubo";
            this.tsmiex3.Click += new System.EventHandler(this.tsmiex3_Click);
            // 
            // sairToolStripMenuItem
            // 
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Size = new System.Drawing.Size(38, 20);
            this.sairToolStripMenuItem.Text = "Sair";
            this.sairToolStripMenuItem.Click += new System.EventHandler(this.sairToolStripMenuItem_Click);
            // 
            // frmmenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblserie);
            this.Controls.Add(this.lblnomealuna);
            this.Controls.Add(this.lbltitulomenu);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmmenu";
            this.Text = "Menu";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbltitulomenu;
        private System.Windows.Forms.Label lblnomealuna;
        private System.Windows.Forms.Label lblserie;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tsmiex1;
        private System.Windows.Forms.ToolStripMenuItem tsminegativo;
        private System.Windows.Forms.ToolStripMenuItem tsmiex3;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
    }
}

