namespace PerfilProfissional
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtName = new TextBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            txtInicial = new TextBox();
            label3 = new Label();
            dateTime = new DateTimePicker();
            label2 = new Label();
            groupBox2 = new GroupBox();
            chkViajar = new CheckBox();
            txtAnos = new TextBox();
            txtPretensao = new TextBox();
            txtArea = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            btnGerar = new Button();
            btnLimpar = new Button();
            txtSaida = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(117, 41);
            txtName.Name = "txtName";
            txtName.Size = new Size(215, 23);
            txtName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 44);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 1;
            label1.Text = "Nome Completo:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.GradientInactiveCaption;
            groupBox1.Controls.Add(txtInicial);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dateTime);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtName);
            groupBox1.Location = new Point(22, 20);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(354, 336);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dados Pessoais";
            // 
            // txtInicial
            // 
            txtInicial.Location = new Point(117, 124);
            txtInicial.MaxLength = 1;
            txtInicial.Name = "txtInicial";
            txtInicial.Size = new Size(44, 23);
            txtInicial.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 127);
            label3.Name = "label3";
            label3.Size = new Size(94, 15);
            label3.TabIndex = 5;
            label3.Text = "Inicial do Nome:";
            // 
            // dateTime
            // 
            dateTime.Format = DateTimePickerFormat.Short;
            dateTime.Location = new Point(117, 81);
            dateTime.Name = "dateTime";
            dateTime.Size = new Size(102, 23);
            dateTime.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 85);
            label2.Name = "label2";
            label2.Size = new Size(101, 15);
            label2.TabIndex = 2;
            label2.Text = "Data Nascimento:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.GradientInactiveCaption;
            groupBox2.Controls.Add(chkViajar);
            groupBox2.Controls.Add(txtAnos);
            groupBox2.Controls.Add(txtPretensao);
            groupBox2.Controls.Add(txtArea);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Location = new Point(382, 20);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(307, 336);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Profissional";
            // 
            // chkViajar
            // 
            chkViajar.AutoSize = true;
            chkViajar.Location = new Point(20, 167);
            chkViajar.Name = "chkViajar";
            chkViajar.Size = new Size(144, 19);
            chkViajar.TabIndex = 6;
            chkViajar.Text = "Disponivel para Viajar?";
            chkViajar.UseVisualStyleBackColor = true;
            // 
            // txtAnos
            // 
            txtAnos.Location = new Point(103, 74);
            txtAnos.Name = "txtAnos";
            txtAnos.Size = new Size(185, 23);
            txtAnos.TabIndex = 4;
            // 
            // txtPretensao
            // 
            txtPretensao.Location = new Point(104, 117);
            txtPretensao.Name = "txtPretensao";
            txtPretensao.Size = new Size(185, 23);
            txtPretensao.TabIndex = 5;
            // 
            // txtArea
            // 
            txtArea.Location = new Point(101, 34);
            txtArea.Name = "txtArea";
            txtArea.Size = new Size(185, 23);
            txtArea.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 120);
            label6.Name = "label6";
            label6.Size = new Size(76, 15);
            label6.TabIndex = 9;
            label6.Text = "Pretensão ($)";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 77);
            label5.Name = "label5";
            label5.Size = new Size(70, 15);
            label5.TabIndex = 8;
            label5.Text = "Expêriencia:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 37);
            label4.Name = "label4";
            label4.Size = new Size(34, 15);
            label4.TabIndex = 7;
            label4.Text = "Área:";
            // 
            // btnGerar
            // 
            btnGerar.Location = new Point(22, 382);
            btnGerar.Name = "btnGerar";
            btnGerar.Size = new Size(80, 34);
            btnGerar.TabIndex = 6;
            btnGerar.Text = "Gerar Perfil";
            btnGerar.UseVisualStyleBackColor = true;
            btnGerar.Click += btnGerar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(108, 382);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(75, 34);
            btnLimpar.TabIndex = 7;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // txtSaida
            // 
            txtSaida.Location = new Point(695, 20);
            txtSaida.Multiline = true;
            txtSaida.Name = "txtSaida";
            txtSaida.ReadOnly = true;
            txtSaida.ScrollBars = ScrollBars.Vertical;
            txtSaida.Size = new Size(433, 336);
            txtSaida.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1140, 450);
            Controls.Add(txtSaida);
            Controls.Add(btnLimpar);
            Controls.Add(btnGerar);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Perfil Profissional";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private Label label1;
        private GroupBox groupBox1;
        private Label label2;
        private DateTimePicker dateTime;
        private Label label3;
        private TextBox txtInicial;
        private GroupBox groupBox2;
        private Label label4;
        private Label label6;
        private Label label5;
        private TextBox txtArea;
        private TextBox txtAnos;
        private TextBox txtPretensao;
        private CheckBox chkViajar;
        private Button btnGerar;
        private Button btnLimpar;
        private TextBox txtSaida;
    }
}
