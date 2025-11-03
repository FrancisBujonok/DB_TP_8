namespace Menu_Gestion_de_envio
{
    partial class FormCrearConductor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCrearConductor));
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            DniConductor = new TextBox();
            NombreConductor = new TextBox();
            ApellidoConductor = new TextBox();
            TelefonoConductor = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            DireccionConductor = new TextBox();
            this.EmailConductor = new TextBox();
            NroLicenciaConductor = new TextBox();
            label10 = new Label();
            pictureBox1 = new PictureBox();
            GenenroConductor = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 92);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(210, 314);
            button1.Name = "button1";
            button1.Size = new Size(161, 56);
            button1.TabIndex = 2;
            button1.Text = "Crear Usuario";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(627, 100);
            button2.Name = "button2";
            button2.Size = new Size(161, 56);
            button2.TabIndex = 3;
            button2.Text = "Modificar Usuario";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(627, 226);
            button3.Name = "button3";
            button3.Size = new Size(161, 56);
            button3.TabIndex = 4;
            button3.Text = "Eliminar Usuario";
            button3.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(62, 81);
            label2.Name = "label2";
            label2.Size = new Size(35, 20);
            label2.TabIndex = 5;
            label2.Text = "Dni:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 136);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 6;
            label3.Text = "Nombre:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 190);
            label4.Name = "label4";
            label4.Size = new Size(69, 20);
            label4.TabIndex = 7;
            label4.Text = "Apellido:";
            // 
            // DniConductor
            // 
            DniConductor.Location = new Point(103, 78);
            DniConductor.Name = "DniConductor";
            DniConductor.Size = new Size(125, 27);
            DniConductor.TabIndex = 8;
            // 
            // NombreConductor
            // 
            NombreConductor.Location = new Point(103, 133);
            NombreConductor.Name = "NombreConductor";
            NombreConductor.Size = new Size(125, 27);
            NombreConductor.TabIndex = 9;
            // 
            // ApellidoConductor
            // 
            ApellidoConductor.Location = new Point(103, 187);
            ApellidoConductor.Name = "ApellidoConductor";
            ApellidoConductor.Size = new Size(125, 27);
            ApellidoConductor.TabIndex = 10;
            // 
            // TelefonoConductor
            // 
            TelefonoConductor.Location = new Point(103, 237);
            TelefonoConductor.Name = "TelefonoConductor";
            TelefonoConductor.Size = new Size(125, 27);
            TelefonoConductor.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 244);
            label5.Name = "label5";
            label5.Size = new Size(70, 20);
            label5.TabIndex = 12;
            label5.Text = "Telefono:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(296, 81);
            label6.Name = "label6";
            label6.Size = new Size(79, 20);
            label6.TabIndex = 13;
            label6.Text = "Direccion: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(311, 136);
            label7.Name = "label7";
            label7.Size = new Size(60, 20);
            label7.TabIndex = 14;
            label7.Text = "Genero:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(322, 190);
            label8.Name = "label8";
            label8.Size = new Size(53, 20);
            label8.TabIndex = 15;
            label8.Text = "Email: ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(281, 240);
            label9.Name = "label9";
            label9.Size = new Size(94, 20);
            label9.TabIndex = 16;
            label9.Text = "Nro Licencia:";
            // 
            // DireccionConductor
            // 
            DireccionConductor.Location = new Point(381, 78);
            DireccionConductor.Name = "DireccionConductor";
            DireccionConductor.Size = new Size(125, 27);
            DireccionConductor.TabIndex = 17;
            // 
            // EmailConductor
            // 
            this.EmailConductor.Location = new Point(381, 187);
            this.EmailConductor.Name = "EmailConductor";
            this.EmailConductor.Size = new Size(125, 27);
            this.EmailConductor.TabIndex = 19;
            // 
            // NroLicenciaConductor
            // 
            NroLicenciaConductor.Location = new Point(381, 237);
            NroLicenciaConductor.Name = "NroLicenciaConductor";
            NroLicenciaConductor.Size = new Size(125, 27);
            NroLicenciaConductor.TabIndex = 20;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 18F);
            label10.Location = new Point(166, 21);
            label10.Name = "label10";
            label10.Size = new Size(244, 41);
            label10.TabIndex = 21;
            label10.Text = "Crear Conductor:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 10);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(606, 428);
            pictureBox1.TabIndex = 22;
            pictureBox1.TabStop = false;
            // 
            // GenenroConductor
            // 
            GenenroConductor.FormattingEnabled = true;
            GenenroConductor.Items.AddRange(new object[] { "Masculino", "Femenino" });
            GenenroConductor.Location = new Point(377, 132);
            GenenroConductor.Name = "GenenroConductor";
            GenenroConductor.Size = new Size(129, 28);
            GenenroConductor.TabIndex = 23;
            // 
            // FormCrearConductor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(GenenroConductor);
            Controls.Add(label10);
            Controls.Add(NroLicenciaConductor);
            Controls.Add(this.EmailConductor);
            Controls.Add(DireccionConductor);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(TelefonoConductor);
            Controls.Add(ApellidoConductor);
            Controls.Add(NombreConductor);
            Controls.Add(DniConductor);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FormCrearConductor";
            Text = "FormCrearConductor";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox DniConductor;
        private TextBox NombreConductor;
        private TextBox ApellidoConductor;
        private TextBox TelefonoConductor;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox DireccionConductor;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox NroLicenciaConductor;
        private Label label10;
        private PictureBox pictureBox1;
        private ComboBox GenenroConductor;
    }
}