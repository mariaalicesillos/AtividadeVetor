namespace AtividadeAppMali
{
    partial class frmex3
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
            this.lblnumeroex3 = new System.Windows.Forms.Label();
            this.txta = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtb = new System.Windows.Forms.TextBox();
            this.btncalcularex3 = new System.Windows.Forms.Button();
            this.btnlimparex3 = new System.Windows.Forms.Button();
            this.btnvoltarex3 = new System.Windows.Forms.Button();
            this.txtpesquisar = new System.Windows.Forms.TextBox();
            this.lblpesquisar = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblnumeroex3
            // 
            this.lblnumeroex3.AutoSize = true;
            this.lblnumeroex3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnumeroex3.Location = new System.Drawing.Point(59, 81);
            this.lblnumeroex3.Name = "lblnumeroex3";
            this.lblnumeroex3.Size = new System.Drawing.Size(253, 24);
            this.lblnumeroex3.TabIndex = 0;
            this.lblnumeroex3.Text = "Escreva 30 números inteiros:";
            // 
            // txta
            // 
            this.txta.Location = new System.Drawing.Point(377, 81);
            this.txta.Multiline = true;
            this.txta.Name = "txta";
            this.txta.Size = new System.Drawing.Size(320, 88);
            this.txta.TabIndex = 1;
            this.txta.TextChanged += new System.EventHandler(this.txta_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(40, 217);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(405, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "Esses números elevados ao cubo são iguais a:";
            // 
            // txtb
            // 
            this.txtb.Enabled = false;
            this.txtb.Location = new System.Drawing.Point(486, 222);
            this.txtb.Multiline = true;
            this.txtb.Name = "txtb";
            this.txtb.Size = new System.Drawing.Size(221, 111);
            this.txtb.TabIndex = 3;
            // 
            // btncalcularex3
            // 
            this.btncalcularex3.Location = new System.Drawing.Point(63, 377);
            this.btncalcularex3.Name = "btncalcularex3";
            this.btncalcularex3.Size = new System.Drawing.Size(116, 44);
            this.btncalcularex3.TabIndex = 6;
            this.btncalcularex3.Text = "Calcular";
            this.btncalcularex3.UseVisualStyleBackColor = true;
            this.btncalcularex3.Click += new System.EventHandler(this.btncalcularex3_Click);
            // 
            // btnlimparex3
            // 
            this.btnlimparex3.Location = new System.Drawing.Point(329, 377);
            this.btnlimparex3.Name = "btnlimparex3";
            this.btnlimparex3.Size = new System.Drawing.Size(116, 44);
            this.btnlimparex3.TabIndex = 8;
            this.btnlimparex3.Text = "Limpar";
            this.btnlimparex3.UseVisualStyleBackColor = true;
            this.btnlimparex3.Click += new System.EventHandler(this.btnlimparex3_Click);
            // 
            // btnvoltarex3
            // 
            this.btnvoltarex3.Location = new System.Drawing.Point(581, 377);
            this.btnvoltarex3.Name = "btnvoltarex3";
            this.btnvoltarex3.Size = new System.Drawing.Size(116, 44);
            this.btnvoltarex3.TabIndex = 9;
            this.btnvoltarex3.Text = "Voltar";
            this.btnvoltarex3.UseVisualStyleBackColor = true;
            this.btnvoltarex3.Click += new System.EventHandler(this.btnvoltarex3_Click);
            // 
            // txtpesquisar
            // 
            this.txtpesquisar.Enabled = false;
            this.txtpesquisar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpesquisar.Location = new System.Drawing.Point(164, 309);
            this.txtpesquisar.Name = "txtpesquisar";
            this.txtpesquisar.Size = new System.Drawing.Size(191, 29);
            this.txtpesquisar.TabIndex = 10;
            this.txtpesquisar.TextChanged += new System.EventHandler(this.txtpesquisar_TextChanged);
            // 
            // lblpesquisar
            // 
            this.lblpesquisar.AutoSize = true;
            this.lblpesquisar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpesquisar.Location = new System.Drawing.Point(40, 309);
            this.lblpesquisar.Name = "lblpesquisar";
            this.lblpesquisar.Size = new System.Drawing.Size(98, 24);
            this.lblpesquisar.TabIndex = 11;
            this.lblpesquisar.Text = "Pesquisar:";
            this.lblpesquisar.Click += new System.EventHandler(this.label2_Click);
            // 
            // frmex3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblpesquisar);
            this.Controls.Add(this.txtpesquisar);
            this.Controls.Add(this.btnvoltarex3);
            this.Controls.Add(this.btnlimparex3);
            this.Controls.Add(this.btncalcularex3);
            this.Controls.Add(this.txtb);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txta);
            this.Controls.Add(this.lblnumeroex3);
            this.Name = "frmex3";
            this.Text = "Exercicio3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblnumeroex3;
        private System.Windows.Forms.TextBox txta;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtb;
        private System.Windows.Forms.Button btncalcularex3;
        private System.Windows.Forms.Button btnlimparex3;
        private System.Windows.Forms.Button btnvoltarex3;
        private System.Windows.Forms.TextBox txtpesquisar;
        private System.Windows.Forms.Label lblpesquisar;
    }
}