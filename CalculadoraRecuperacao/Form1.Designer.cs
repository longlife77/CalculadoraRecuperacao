namespace CalculadoraRecuperacao
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnResultado = new System.Windows.Forms.Button();
            this.rabSoma = new System.Windows.Forms.RadioButton();
            this.rabSubtracao = new System.Windows.Forms.RadioButton();
            this.rabDivisao = new System.Windows.Forms.RadioButton();
            this.rabMultiplicacao = new System.Windows.Forms.RadioButton();
            this.txbNumero1 = new System.Windows.Forms.TextBox();
            this.txbNumero2 = new System.Windows.Forms.TextBox();
            this.lblResultado = new System.Windows.Forms.Label();
            this.pibCalculadora = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pibCalculadora)).BeginInit();
            this.SuspendLayout();
            // 
            // btnResultado
            // 
            this.btnResultado.Location = new System.Drawing.Point(51, 279);
            this.btnResultado.Name = "btnResultado";
            this.btnResultado.Size = new System.Drawing.Size(75, 23);
            this.btnResultado.TabIndex = 0;
            this.btnResultado.Text = "Resultado";
            this.btnResultado.UseVisualStyleBackColor = true;
            this.btnResultado.Click += new System.EventHandler(this.btnResultado_Click);
            // 
            // rabSoma
            // 
            this.rabSoma.AutoSize = true;
            this.rabSoma.Location = new System.Drawing.Point(40, 114);
            this.rabSoma.Name = "rabSoma";
            this.rabSoma.Size = new System.Drawing.Size(31, 17);
            this.rabSoma.TabIndex = 1;
            this.rabSoma.TabStop = true;
            this.rabSoma.Text = "+";
            this.rabSoma.UseVisualStyleBackColor = true;
            // 
            // rabSubtracao
            // 
            this.rabSubtracao.AutoSize = true;
            this.rabSubtracao.Location = new System.Drawing.Point(40, 137);
            this.rabSubtracao.Name = "rabSubtracao";
            this.rabSubtracao.Size = new System.Drawing.Size(28, 17);
            this.rabSubtracao.TabIndex = 2;
            this.rabSubtracao.TabStop = true;
            this.rabSubtracao.Text = "-";
            this.rabSubtracao.UseVisualStyleBackColor = true;
            // 
            // rabDivisao
            // 
            this.rabDivisao.AutoSize = true;
            this.rabDivisao.Location = new System.Drawing.Point(41, 160);
            this.rabDivisao.Name = "rabDivisao";
            this.rabDivisao.Size = new System.Drawing.Size(30, 17);
            this.rabDivisao.TabIndex = 3;
            this.rabDivisao.TabStop = true;
            this.rabDivisao.Text = "/";
            this.rabDivisao.UseVisualStyleBackColor = true;
            // 
            // rabMultiplicacao
            // 
            this.rabMultiplicacao.AutoSize = true;
            this.rabMultiplicacao.Location = new System.Drawing.Point(40, 183);
            this.rabMultiplicacao.Name = "rabMultiplicacao";
            this.rabMultiplicacao.Size = new System.Drawing.Size(30, 17);
            this.rabMultiplicacao.TabIndex = 4;
            this.rabMultiplicacao.TabStop = true;
            this.rabMultiplicacao.Text = "x";
            this.rabMultiplicacao.UseVisualStyleBackColor = true;
            // 
            // txbNumero1
            // 
            this.txbNumero1.Location = new System.Drawing.Point(40, 77);
            this.txbNumero1.Name = "txbNumero1";
            this.txbNumero1.Size = new System.Drawing.Size(100, 20);
            this.txbNumero1.TabIndex = 5;
            // 
            // txbNumero2
            // 
            this.txbNumero2.Location = new System.Drawing.Point(40, 206);
            this.txbNumero2.Name = "txbNumero2";
            this.txbNumero2.Size = new System.Drawing.Size(100, 20);
            this.txbNumero2.TabIndex = 6;
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Location = new System.Drawing.Point(61, 246);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(0, 13);
            this.lblResultado.TabIndex = 7;
            // 
            // pibCalculadora
            // 
            this.pibCalculadora.Image = global::CalculadoraRecuperacao.Properties.Resources.calculadora1;
            this.pibCalculadora.Location = new System.Drawing.Point(162, 81);
            this.pibCalculadora.Name = "pibCalculadora";
            this.pibCalculadora.Size = new System.Drawing.Size(100, 145);
            this.pibCalculadora.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pibCalculadora.TabIndex = 8;
            this.pibCalculadora.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(274, 328);
            this.Controls.Add(this.pibCalculadora);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.txbNumero2);
            this.Controls.Add(this.txbNumero1);
            this.Controls.Add(this.rabMultiplicacao);
            this.Controls.Add(this.rabDivisao);
            this.Controls.Add(this.rabSubtracao);
            this.Controls.Add(this.rabSoma);
            this.Controls.Add(this.btnResultado);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "CALCULADORA";
            ((System.ComponentModel.ISupportInitialize)(this.pibCalculadora)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnResultado;
        private System.Windows.Forms.RadioButton rabSoma;
        private System.Windows.Forms.RadioButton rabSubtracao;
        private System.Windows.Forms.RadioButton rabDivisao;
        private System.Windows.Forms.RadioButton rabMultiplicacao;
        private System.Windows.Forms.TextBox txbNumero1;
        private System.Windows.Forms.TextBox txbNumero2;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.PictureBox pibCalculadora;
    }
}

