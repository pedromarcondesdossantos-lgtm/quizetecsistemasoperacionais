namespace GRUPO_5_QUIZ
{
    partial class pergunta5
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pergunta5));
            label1 = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton4 = new RadioButton();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Tahoma", 38.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(7, 9);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(1346, 62);
            label1.TabIndex = 0;
            label1.Text = "Qual a principal função de um sistema operacional?";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.BackColor = Color.Transparent;
            radioButton1.Font = new Font("Tahoma", 21.75F, FontStyle.Bold | FontStyle.Italic);
            radioButton1.ForeColor = Color.FromArgb(0, 0, 64);
            radioButton1.Location = new Point(113, 205);
            radioButton1.Margin = new Padding(2);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(1299, 74);
            radioButton1.TabIndex = 1;
            radioButton1.TabStop = true;
            radioButton1.Text = "A)Transcodificação Molecular de Hardware: Modificar a estrutura física dos chips para \r\ntransformar uma placa de vídeo em memória RAM através de software.";
            radioButton1.UseVisualStyleBackColor = false;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.BackColor = Color.Transparent;
            radioButton2.Font = new Font("Tahoma", 21.75F, FontStyle.Bold | FontStyle.Italic);
            radioButton2.ForeColor = Color.FromArgb(0, 0, 64);
            radioButton2.Location = new Point(113, 301);
            radioButton2.Margin = new Padding(20);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(1209, 74);
            radioButton2.TabIndex = 2;
            radioButton2.TabStop = true;
            radioButton2.Text = "B)Sincronização Gravitacional de Dados: Ajustar a velocidade de leitura do disco\r\n rígido com base na altitude e na gravidade local do usuário.";
            radioButton2.UseVisualStyleBackColor = false;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.BackColor = Color.Transparent;
            radioButton3.Font = new Font("Tahoma", 21.75F, FontStyle.Bold | FontStyle.Italic);
            radioButton3.ForeColor = Color.FromArgb(0, 0, 64);
            radioButton3.Location = new Point(128, 397);
            radioButton3.Margin = new Padding(2);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(1185, 74);
            radioButton3.TabIndex = 3;
            radioButton3.TabStop = true;
            radioButton3.Text = "C)Gerenciamento de Recursos: Controlar a distribuição do uso do processador,\r\n da memória RAM e dos arquivos entre os programas abertos.";
            radioButton3.UseVisualStyleBackColor = false;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.BackColor = Color.Transparent;
            radioButton4.Font = new Font("Tahoma", 21.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            radioButton4.ForeColor = Color.FromArgb(0, 0, 64);
            radioButton4.Location = new Point(128, 501);
            radioButton4.Margin = new Padding(2);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(923, 74);
            radioButton4.TabIndex = 4;
            radioButton4.TabStop = true;
            radioButton4.Text = "D)Edição de Imagem e Video: Aplica filtros, recorta imagens,\r\n altera composições em imagens e videos.";
            radioButton4.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 0, 64);
            button1.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(1010, 545);
            button1.Margin = new Padding(40);
            button1.Name = "button1";
            button1.Size = new Size(343, 155);
            button1.TabIndex = 5;
            button1.Text = "CONFIRMAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pergunta5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1370, 749);
            Controls.Add(button1);
            Controls.Add(radioButton4);
            Controls.Add(radioButton3);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(label1);
            Margin = new Padding(2);
            Name = "pergunta5";
            Text = "pergunta5";
            Load += pergunta5_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private Button button1;
    }
}