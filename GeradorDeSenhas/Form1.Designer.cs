namespace GeradorDeSenhas
{
    partial class Form1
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
            label1 = new Label();
            numComprimento = new NumericUpDown();
            btnGerar = new Button();
            txtSenha = new TextBox();
            btnCopiar = new Button();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)numComprimento).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(52, 36);
            label1.Name = "label1";
            label1.Size = new Size(140, 30);
            label1.TabIndex = 0;
            label1.Text = "Comprimento";
            // 
            // numComprimento
            // 
            numComprimento.Location = new Point(52, 84);
            numComprimento.Name = "numComprimento";
            numComprimento.Size = new Size(210, 35);
            numComprimento.TabIndex = 1;
            numComprimento.Value = new decimal(new int[] { 12, 0, 0, 0 });
            // 
            // btnGerar
            // 
            btnGerar.Location = new Point(52, 314);
            btnGerar.Name = "btnGerar";
            btnGerar.Size = new Size(182, 40);
            btnGerar.TabIndex = 2;
            btnGerar.Text = "Gerar Senha";
            btnGerar.UseVisualStyleBackColor = true;
            btnGerar.Click += btnGerar_Click;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(471, 197);
            txtSenha.Name = "txtSenha";
            txtSenha.ReadOnly = true;
            txtSenha.Size = new Size(175, 35);
            txtSenha.TabIndex = 3;
            // 
            // btnCopiar
            // 
            btnCopiar.Location = new Point(495, 284);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(131, 40);
            btnCopiar.TabIndex = 4;
            btnCopiar.Text = "Copiar";
            btnCopiar.UseVisualStyleBackColor = true;
            btnCopiar.Click += btnCopiar_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(56, 143);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(187, 34);
            checkBox1.TabIndex = 5;
            checkBox1.Text = "Incluir Números";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(56, 197);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(275, 34);
            checkBox2.TabIndex = 6;
            checkBox2.Text = "Incluir Símbolos especiais";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(checkBox2);
            Controls.Add(checkBox1);
            Controls.Add(btnCopiar);
            Controls.Add(txtSenha);
            Controls.Add(btnGerar);
            Controls.Add(numComprimento);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numComprimento).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown numComprimento;
        private Button btnGerar;
        private TextBox txtSenha;
        private Button btnCopiar;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
    }
}
