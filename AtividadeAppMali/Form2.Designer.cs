namespace AtividadeAppMali
{
    partial class frmex1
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
            this.lblescreva1 = new System.Windows.Forms.Label();
            this.txta = new System.Windows.Forms.TextBox();
            this.lblescreva2 = new System.Windows.Forms.Label();
            this.txtb = new System.Windows.Forms.TextBox();
            this.btncalcularex1 = new System.Windows.Forms.Button();
            this.btnvoltarex1 = new System.Windows.Forms.Button();
            this.btnlimparex1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblescreva1
            // 
            this.lblescreva1.AutoSize = true;
            this.lblescreva1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblescreva1.Location = new System.Drawing.Point(58, 88);
            this.lblescreva1.Name = "lblescreva1";
            this.lblescreva1.Size = new System.Drawing.Size(253, 24);
            this.lblescreva1.TabIndex = 0;
            this.lblescreva1.Text = "Escreva 15 números inteiros:";
            // 
            // txta
            // 
            this.txta.Location = new System.Drawing.Point(372, 88);
            this.txta.Multiline = true;
            this.txta.Name = "txta";
            this.txta.Size = new System.Drawing.Size(332, 96);
            this.txta.TabIndex = 1;
            // 
            // lblescreva2
            // 
            this.lblescreva2.AutoSize = true;
            this.lblescreva2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblescreva2.Location = new System.Drawing.Point(58, 262);
            this.lblescreva2.Name = "lblescreva2";
            this.lblescreva2.Size = new System.Drawing.Size(337, 24);
            this.lblescreva2.TabIndex = 2;
            this.lblescreva2.Text = "O quadrado desses números é igual a:";
            // 
            // txtb
            // 
            this.txtb.Enabled = false;
            this.txtb.Location = new System.Drawing.Point(418, 262);
            this.txtb.Multiline = true;
            this.txtb.Name = "txtb";
            this.txtb.Size = new System.Drawing.Size(286, 87);
            this.txtb.TabIndex = 3;
            // 
            // btncalcularex1
            // 
            this.btncalcularex1.Location = new System.Drawing.Point(81, 380);
            this.btncalcularex1.Name = "btncalcularex1";
            this.btncalcularex1.Size = new System.Drawing.Size(116, 44);
            this.btncalcularex1.TabIndex = 4;
            this.btncalcularex1.Text = "Calcular";
            this.btncalcularex1.UseVisualStyleBackColor = true;
            this.btncalcularex1.Click += new System.EventHandler(this.btncalcularex1_Click);
            // 
            // btnvoltarex1
            // 
            this.btnvoltarex1.Location = new System.Drawing.Point(572, 380);
            this.btnvoltarex1.Name = "btnvoltarex1";
            this.btnvoltarex1.Size = new System.Drawing.Size(116, 44);
            this.btnvoltarex1.TabIndex = 5;
            this.btnvoltarex1.Text = "Voltar";
            this.btnvoltarex1.UseVisualStyleBackColor = true;
            this.btnvoltarex1.Click += new System.EventHandler(this.btnvoltarex1_Click);
            // 
            // btnlimparex1
            // 
            this.btnlimparex1.Location = new System.Drawing.Point(326, 380);
            this.btnlimparex1.Name = "btnlimparex1";
            this.btnlimparex1.Size = new System.Drawing.Size(116, 44);
            this.btnlimparex1.TabIndex = 6;
            this.btnlimparex1.Text = "Limpar";
            this.btnlimparex1.UseVisualStyleBackColor = true;
            this.btnlimparex1.Click += new System.EventHandler(this.btnlimparex1_Click);
            // 
            // frmex1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnlimparex1);
            this.Controls.Add(this.btnvoltarex1);
            this.Controls.Add(this.btncalcularex1);
            this.Controls.Add(this.txtb);
            this.Controls.Add(this.lblescreva2);
            this.Controls.Add(this.txta);
            this.Controls.Add(this.lblescreva1);
            this.Name = "frmex1";
            this.Text = "Exercicio1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblescreva1;
        private System.Windows.Forms.TextBox txta;
        private System.Windows.Forms.Label lblescreva2;
        private System.Windows.Forms.TextBox txtb;
        private System.Windows.Forms.Button btncalcularex1;
        private System.Windows.Forms.Button btnvoltarex1;
        private System.Windows.Forms.Button btnlimparex1;
    }
}