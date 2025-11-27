namespace AtividadeAppMali
{
    partial class frmexercicio2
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
            this.lblnumerospositivos = new System.Windows.Forms.Label();
            this.txta = new System.Windows.Forms.TextBox();
            this.lblnumeronegativo = new System.Windows.Forms.Label();
            this.txtb = new System.Windows.Forms.TextBox();
            this.btncalcularex2 = new System.Windows.Forms.Button();
            this.btnlimparex2 = new System.Windows.Forms.Button();
            this.btnvoltarex2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblnumerospositivos
            // 
            this.lblnumerospositivos.AutoSize = true;
            this.lblnumerospositivos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnumerospositivos.Location = new System.Drawing.Point(50, 79);
            this.lblnumerospositivos.Name = "lblnumerospositivos";
            this.lblnumerospositivos.Size = new System.Drawing.Size(330, 24);
            this.lblnumerospositivos.TabIndex = 0;
            this.lblnumerospositivos.Text = "Escreva 10 números inteiros positivos:";
            // 
            // txta
            // 
            this.txta.Location = new System.Drawing.Point(428, 84);
            this.txta.Multiline = true;
            this.txta.Name = "txta";
            this.txta.Size = new System.Drawing.Size(177, 87);
            this.txta.TabIndex = 1;
            // 
            // lblnumeronegativo
            // 
            this.lblnumeronegativo.AutoSize = true;
            this.lblnumeronegativo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnumeronegativo.Location = new System.Drawing.Point(50, 263);
            this.lblnumeronegativo.Name = "lblnumeronegativo";
            this.lblnumeronegativo.Size = new System.Drawing.Size(301, 24);
            this.lblnumeronegativo.TabIndex = 2;
            this.lblnumeronegativo.Text = "Esses números negativados ficam:";
            // 
            // txtb
            // 
            this.txtb.Enabled = false;
            this.txtb.Location = new System.Drawing.Point(428, 263);
            this.txtb.Multiline = true;
            this.txtb.Name = "txtb";
            this.txtb.Size = new System.Drawing.Size(268, 71);
            this.txtb.TabIndex = 3;
            // 
            // btncalcularex2
            // 
            this.btncalcularex2.Location = new System.Drawing.Point(54, 370);
            this.btncalcularex2.Name = "btncalcularex2";
            this.btncalcularex2.Size = new System.Drawing.Size(116, 44);
            this.btncalcularex2.TabIndex = 5;
            this.btncalcularex2.Text = "Calcular";
            this.btncalcularex2.UseVisualStyleBackColor = true;
            this.btncalcularex2.Click += new System.EventHandler(this.btncalcularex2_Click);
            // 
            // btnlimparex2
            // 
            this.btnlimparex2.Location = new System.Drawing.Point(332, 370);
            this.btnlimparex2.Name = "btnlimparex2";
            this.btnlimparex2.Size = new System.Drawing.Size(116, 44);
            this.btnlimparex2.TabIndex = 7;
            this.btnlimparex2.Text = "Limpar";
            this.btnlimparex2.UseVisualStyleBackColor = true;
            this.btnlimparex2.Click += new System.EventHandler(this.btnlimparex2_Click);
            // 
            // btnvoltarex2
            // 
            this.btnvoltarex2.Location = new System.Drawing.Point(580, 370);
            this.btnvoltarex2.Name = "btnvoltarex2";
            this.btnvoltarex2.Size = new System.Drawing.Size(116, 44);
            this.btnvoltarex2.TabIndex = 8;
            this.btnvoltarex2.Text = "Voltar";
            this.btnvoltarex2.UseVisualStyleBackColor = true;
            this.btnvoltarex2.Click += new System.EventHandler(this.btnvoltarex2_Click);
            // 
            // frmexercicio2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnvoltarex2);
            this.Controls.Add(this.btnlimparex2);
            this.Controls.Add(this.btncalcularex2);
            this.Controls.Add(this.txtb);
            this.Controls.Add(this.lblnumeronegativo);
            this.Controls.Add(this.txta);
            this.Controls.Add(this.lblnumerospositivos);
            this.Name = "frmexercicio2";
            this.Text = "Exercicio2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblnumerospositivos;
        private System.Windows.Forms.TextBox txta;
        private System.Windows.Forms.Label lblnumeronegativo;
        private System.Windows.Forms.TextBox txtb;
        private System.Windows.Forms.Button btncalcularex2;
        private System.Windows.Forms.Button btnlimparex2;
        private System.Windows.Forms.Button btnvoltarex2;
    }
}