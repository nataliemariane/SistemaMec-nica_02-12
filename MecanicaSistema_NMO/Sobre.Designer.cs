namespace MecanicaSistema_NMO
{
    partial class Sobre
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sobre));
            label1 = new Label();
            btnvoltar = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Maroon;
            label1.Font = new Font("Verdana", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(118, 83);
            label1.Name = "label1";
            label1.Size = new Size(598, 23);
            label1.TabIndex = 0;
            label1.Text = "Bem-vindo ao nosso Sistema de Gestão de Oficina Mecânica!";
            //label1.Click += this.label1_Click;
            // 
            // btnvoltar
            // 
            btnvoltar.BackColor = Color.Firebrick;
            btnvoltar.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnvoltar.ForeColor = SystemColors.ControlLightLight;
            btnvoltar.Location = new Point(304, 283);
            btnvoltar.Name = "btnvoltar";
            btnvoltar.Size = new Size(185, 64);
            btnvoltar.TabIndex = 1;
            btnvoltar.Text = "Voltar";
            btnvoltar.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Firebrick;
            label2.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(12, 173);
            label2.Name = "label2";
            label2.Size = new Size(763, 16);
            label2.TabIndex = 2;
            label2.Text = "Nosso objetivo é oferecer serviços de manutenção e reparação automotiva com qualidade, segurança e eficiência";
            // 
            // Sobre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(btnvoltar);
            Controls.Add(label1);
            Name = "Sobre";
            Text = "Sobre";
            //Load += this.Sobre_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnvoltar;
        private Label label2;
    }
}