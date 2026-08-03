namespace GRUPO_5_QUIZ
{
    partial class resultado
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(resultado));
            label1 = new Label();
            button1 = new Button();
            REINICIAR = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 80.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(358, 6);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(663, 142);
            label1.TabIndex = 0;
            label1.Text = "RESULTADO";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ButtonFace;
            button1.Font = new Font("Segoe UI", 44.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(0, 0, 64);
            button1.Location = new Point(17, 466);
            button1.Margin = new Padding(4, 3, 4, 3);
            button1.Name = "button1";
            button1.Size = new Size(390, 210);
            button1.TabIndex = 1;
            button1.Text = "MOSTRAR RESULTADO";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // REINICIAR
            // 
            REINICIAR.BackColor = Color.FromArgb(0, 0, 64);
            REINICIAR.Font = new Font("Segoe UI", 44.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            REINICIAR.ForeColor = Color.White;
            REINICIAR.Location = new Point(953, 466);
            REINICIAR.Margin = new Padding(3, 2, 3, 2);
            REINICIAR.Name = "REINICIAR";
            REINICIAR.Size = new Size(390, 210);
            REINICIAR.TabIndex = 2;
            REINICIAR.Text = "REINICIAR";
            REINICIAR.UseVisualStyleBackColor = false;
            REINICIAR.Click += REINICIAR_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Lime;
            label2.Location = new Point(17, 220);
            label2.Name = "label2";
            label2.Size = new Size(334, 86);
            label2.TabIndex = 3;
            label2.Text = "ACERTOS:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Red;
            label3.Location = new Point(95, 377);
            label3.Name = "label3";
            label3.Size = new Size(256, 86);
            label3.TabIndex = 4;
            label3.Text = "ERROS:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(338, 220);
            label4.Name = "label4";
            label4.Size = new Size(65, 86);
            label4.TabIndex = 5;
            label4.Text = "?";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(338, 377);
            label5.Name = "label5";
            label5.Size = new Size(65, 86);
            label5.TabIndex = 6;
            label5.Text = "?";
            label5.Click += label5_Click;
            // 
            // resultado
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1370, 749);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(REINICIAR);
            Controls.Add(button1);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "resultado";
            Text = "resultado";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button REINICIAR;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}