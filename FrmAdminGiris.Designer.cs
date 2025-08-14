namespace YurtOtomasyon2
{
    partial class FrmAdminGiris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAdminGiris));
            label1 = new Label();
            txtKullaniciAd = new TextBox();
            btnGirisAdmin = new Button();
            label2 = new Label();
            txtSifre = new TextBox();
            label3 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(52, 119);
            label1.Name = "label1";
            label1.Size = new Size(119, 28);
            label1.TabIndex = 0;
            label1.Text = "Kullanıcı Ad:";
            label1.Click += label1_Click;
            // 
            // txtKullaniciAd
            // 
            txtKullaniciAd.Font = new Font("Segoe UI", 12F);
            txtKullaniciAd.Location = new Point(177, 119);
            txtKullaniciAd.Name = "txtKullaniciAd";
            txtKullaniciAd.Size = new Size(338, 34);
            txtKullaniciAd.TabIndex = 1;
            // 
            // btnGirisAdmin
            // 
            btnGirisAdmin.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGirisAdmin.Location = new Point(399, 229);
            btnGirisAdmin.Name = "btnGirisAdmin";
            btnGirisAdmin.Size = new Size(116, 42);
            btnGirisAdmin.TabIndex = 3;
            btnGirisAdmin.Text = "Giriş";
            btnGirisAdmin.UseVisualStyleBackColor = true;
            btnGirisAdmin.Click += btnGirisAdmin_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(102, 159);
            label2.Name = "label2";
            label2.Size = new Size(55, 28);
            label2.TabIndex = 0;
            label2.Text = "Şifre:";
            label2.Click += label1_Click;
            // 
            // txtSifre
            // 
            txtSifre.Font = new Font("Segoe UI", 12F);
            txtSifre.Location = new Point(177, 159);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(338, 34);
            txtSifre.TabIndex = 2;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Franklin Gothic Demi", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.White;
            label3.Location = new Point(74, 16);
            label3.Name = "label3";
            label3.Size = new Size(481, 36);
            label3.TabIndex = 4;
            label3.Text = "Öğrenci Yurt Kayıt Otomasyon Sistemi";
            label3.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkSlateGray;
            panel1.Controls.Add(label3);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(638, 69);
            panel1.TabIndex = 5;
            // 
            // FrmAdminGiris
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSeaGreen;
            ClientSize = new Size(662, 355);
            Controls.Add(panel1);
            Controls.Add(btnGirisAdmin);
            Controls.Add(txtSifre);
            Controls.Add(label2);
            Controls.Add(txtKullaniciAd);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAdminGiris";
            Text = "FrmAdminGiris";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtKullaniciAd;
        private Button btnGirisAdmin;
        private Label label2;
        private TextBox txtSifre;
        private Label label3;
        private Panel panel1;
    }
}