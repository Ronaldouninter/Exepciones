namespace Exepciones
{
    partial class FormExcepciones
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btnDolares = new System.Windows.Forms.Button();
            this.Textbpesos = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnBoliv = new System.Windows.Forms.Button();
            this.btnYen = new System.Windows.Forms.Button();
            this.btnEuros = new System.Windows.Forms.Button();
            this.btnsalir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(139, 93);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Introduce Pesos (MXN)";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnDolares
            // 
            this.btnDolares.Location = new System.Drawing.Point(60, 128);
            this.btnDolares.Name = "btnDolares";
            this.btnDolares.Size = new System.Drawing.Size(75, 23);
            this.btnDolares.TabIndex = 1;
            this.btnDolares.Text = "Dolares";
            this.btnDolares.UseVisualStyleBackColor = true;
            this.btnDolares.Click += new System.EventHandler(this.btnDolares_Click);
            // 
            // Textbpesos
            // 
            this.Textbpesos.Location = new System.Drawing.Point(295, 90);
            this.Textbpesos.Name = "Textbpesos";
            this.Textbpesos.Size = new System.Drawing.Size(100, 20);
            this.Textbpesos.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(162, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "CASA DE CAMBIO NUÑEZ";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // btnBoliv
            // 
            this.btnBoliv.Location = new System.Drawing.Point(165, 128);
            this.btnBoliv.Name = "btnBoliv";
            this.btnBoliv.Size = new System.Drawing.Size(75, 23);
            this.btnBoliv.TabIndex = 4;
            this.btnBoliv.Text = "Bolivares";
            this.btnBoliv.UseVisualStyleBackColor = true;
            this.btnBoliv.Click += new System.EventHandler(this.btnBoliv_Click);
            // 
            // btnYen
            // 
            this.btnYen.Location = new System.Drawing.Point(275, 128);
            this.btnYen.Name = "btnYen";
            this.btnYen.Size = new System.Drawing.Size(75, 23);
            this.btnYen.TabIndex = 5;
            this.btnYen.Text = "Yenes";
            this.btnYen.UseVisualStyleBackColor = true;
            this.btnYen.Click += new System.EventHandler(this.btnYen_Click);
            // 
            // btnEuros
            // 
            this.btnEuros.Location = new System.Drawing.Point(376, 128);
            this.btnEuros.Name = "btnEuros";
            this.btnEuros.Size = new System.Drawing.Size(75, 23);
            this.btnEuros.TabIndex = 6;
            this.btnEuros.Text = "Euros";
            this.btnEuros.UseVisualStyleBackColor = true;
            this.btnEuros.Click += new System.EventHandler(this.btnEuros_Click);
            // 
            // btnsalir
            // 
            this.btnsalir.Location = new System.Drawing.Point(461, 12);
            this.btnsalir.Name = "btnsalir";
            this.btnsalir.Size = new System.Drawing.Size(61, 24);
            this.btnsalir.TabIndex = 7;
            this.btnsalir.Text = "Salir";
            this.btnsalir.UseVisualStyleBackColor = true;
            this.btnsalir.Click += new System.EventHandler(this.btnsalir_Click);
            // 
            // FormExcepciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 184);
            this.Controls.Add(this.btnsalir);
            this.Controls.Add(this.btnEuros);
            this.Controls.Add(this.btnYen);
            this.Controls.Add(this.btnBoliv);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Textbpesos);
            this.Controls.Add(this.btnDolares);
            this.Controls.Add(this.label1);
            this.Name = "FormExcepciones";
            this.Text = " ";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnDolares;
        private System.Windows.Forms.TextBox Textbpesos;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnBoliv;
        private System.Windows.Forms.Button btnYen;
        private System.Windows.Forms.Button btnEuros;
        private System.Windows.Forms.Button btnsalir;
    }
}

