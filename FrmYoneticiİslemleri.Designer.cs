namespace YurtOtomasyon2
{
    partial class FrmYoneticiİslemleri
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmYoneticiİslemleri));
            txtYonetici = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtKullanici = new TextBox();
            label3 = new Label();
            txtSifreYonetici = new TextBox();
            btnKaydetY = new Button();
            btnSilY = new Button();
            btnGuncelY = new Button();
            dataGridView6 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView6).BeginInit();
            SuspendLayout();
            // 
            // txtYonetici
            // 
            txtYonetici.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtYonetici.Location = new Point(138, 35);
            txtYonetici.Name = "txtYonetici";
            txtYonetici.Size = new Size(278, 30);
            txtYonetici.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 35);
            label1.Name = "label1";
            label1.Size = new Size(81, 20);
            label1.TabIndex = 2;
            label1.Text = "Yönetici id:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 71);
            label2.Name = "label2";
            label2.Size = new Size(91, 20);
            label2.TabIndex = 2;
            label2.Text = "Kullanıcı Ad:";
            // 
            // txtKullanici
            // 
            txtKullanici.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtKullanici.Location = new Point(138, 71);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(278, 30);
            txtKullanici.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 107);
            label3.Name = "label3";
            label3.Size = new Size(42, 20);
            label3.TabIndex = 2;
            label3.Text = "Şifre:";
            // 
            // txtSifreYonetici
            // 
            txtSifreYonetici.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtSifreYonetici.Location = new Point(138, 107);
            txtSifreYonetici.Name = "txtSifreYonetici";
            txtSifreYonetici.Size = new Size(278, 30);
            txtSifreYonetici.TabIndex = 3;
            // 
            // btnKaydetY
            // 
            btnKaydetY.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydetY.Location = new Point(20, 167);
            btnKaydetY.Name = "btnKaydetY";
            btnKaydetY.Size = new Size(128, 40);
            btnKaydetY.TabIndex = 4;
            btnKaydetY.Text = "Kaydet";
            btnKaydetY.UseVisualStyleBackColor = true;
            btnKaydetY.Click += btnKaydetY_Click;
            // 
            // btnSilY
            // 
            btnSilY.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSilY.Location = new Point(154, 167);
            btnSilY.Name = "btnSilY";
            btnSilY.Size = new Size(128, 40);
            btnSilY.TabIndex = 4;
            btnSilY.Text = "Sil";
            btnSilY.UseVisualStyleBackColor = true;
            btnSilY.Click += btnSilY_Click;
            // 
            // btnGuncelY
            // 
            btnGuncelY.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGuncelY.Location = new Point(288, 167);
            btnGuncelY.Name = "btnGuncelY";
            btnGuncelY.Size = new Size(128, 40);
            btnGuncelY.TabIndex = 4;
            btnGuncelY.Text = "Güncelle";
            btnGuncelY.UseVisualStyleBackColor = true;
            btnGuncelY.Click += btnGuncelY_Click;
            // 
            // dataGridView6
            // 
            dataGridView6.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView6.Location = new Point(12, 213);
            dataGridView6.Name = "dataGridView6";
            dataGridView6.RowHeadersWidth = 51;
            dataGridView6.Size = new Size(425, 188);
            dataGridView6.TabIndex = 5;
            dataGridView6.CellClick += dataGridView6_CellClick;
            dataGridView6.CellContentClick += dataGridView6_CellContentClick;
            // 
            // FrmYoneticiİslemleri
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 255);
            ClientSize = new Size(456, 450);
            Controls.Add(dataGridView6);
            Controls.Add(btnGuncelY);
            Controls.Add(btnSilY);
            Controls.Add(btnKaydetY);
            Controls.Add(txtSifreYonetici);
            Controls.Add(label3);
            Controls.Add(txtKullanici);
            Controls.Add(label2);
            Controls.Add(txtYonetici);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmYoneticiİslemleri";
            Text = "Yönetici İşlemleri";
            Load += FrmYoneticiİslemleri_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView6).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtYonetici;
        private Label label1;
        private Label label2;
        private TextBox txtKullanici;
        private Label label3;
        private TextBox txtSifreYonetici;
        private Button btnKaydetY;
        private Button btnSilY;
        private Button btnGuncelY;
        private DataGridView dataGridView6;
    }
}