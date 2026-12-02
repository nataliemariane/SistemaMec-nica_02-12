namespace MecanicaSistema_NMO
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            txtlogin = new TextBox();
            txtsenha = new TextBox();
            label2 = new Label();
            button1 = new Button();
            btnlogar = new Button();
            label1 = new Label();
            label3 = new Label();
            txtsenha1 = new TextBox();
            txtlogin1 = new TextBox();
            SuspendLayout();
            // 
            // txtlogin
            // 
            txtlogin.Location = new Point(279, 110);
            txtlogin.Name = "txtlogin";
            txtlogin.Size = new Size(280, 23);
            txtlogin.TabIndex = 1;
            // 
            // txtsenha
            // 
            txtsenha.Location = new Point(293, 177);
            txtsenha.Name = "txtsenha";
            txtsenha.Size = new Size(214, 23);
            txtsenha.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(207, 162);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 3;
            label2.Text = "label2";
            // 
            // button1
            // 
            button1.Location = new Point(329, 300);
            button1.Name = "button1";
            button1.Size = new Size(112, 37);
            button1.TabIndex = 4;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // btnlogar
            // 
            btnlogar.BackColor = Color.MistyRose;
            btnlogar.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnlogar.ForeColor = Color.Maroon;
            btnlogar.Location = new Point(269, 293);
            btnlogar.Name = "btnlogar";
            btnlogar.Size = new Size(284, 50);
            btnlogar.TabIndex = 0;
            btnlogar.Text = "Logar";
            btnlogar.UseVisualStyleBackColor = false;
            btnlogar.Click += btnlogar_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Verdana", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(176, 142);
            label1.Name = "label1";
            label1.Size = new Size(77, 23);
            label1.TabIndex = 1;
            label1.Text = "Login:";
            label1.Click += label1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Verdana", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(176, 212);
            label3.Name = "label3";
            label3.Size = new Size(86, 23);
            label3.TabIndex = 2;
            label3.Text = "Senha:";
            // 
            // txtsenha1
            // 
            txtsenha1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtsenha1.Location = new Point(269, 216);
            txtsenha1.Name = "txtsenha1";
            txtsenha1.Size = new Size(284, 35);
            txtsenha1.TabIndex = 3;
            // 
            // txtlogin1
            // 
            txtlogin1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtlogin1.ForeColor = Color.Maroon;
            txtlogin1.Location = new Point(269, 142);
            txtlogin1.Name = "txtlogin1";
            txtlogin1.Size = new Size(284, 35);
            txtlogin1.TabIndex = 4;
            // 
            // Login
            // 
            BackColor = Color.Maroon;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(744, 449);
            Controls.Add(txtlogin1);
            Controls.Add(txtsenha1);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(btnlogar);
            Name = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        //private Label Login;
        private TextBox txtlogin;
        private TextBox txtsenha;
        private Label label2;
        private Button button1;
        private Button btnlogar;
        private Label label1;
        private Label label3;
        private TextBox txtsenha1;
        private TextBox txtlogin1;
    }
}
