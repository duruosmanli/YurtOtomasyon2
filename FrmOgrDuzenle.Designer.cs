namespace YurtOtomasyon2
{
    partial class FrmOgrDuzenle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmOgrDuzenle));
            btnGuncelle = new Button();
            rchAdres = new RichTextBox();
            cmbOdaNo = new ComboBox();
            cmbBolum = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            mskDogum = new MaskedTextBox();
            mskVeliTel = new MaskedTextBox();
            mskOgrTel = new MaskedTextBox();
            mskTc = new MaskedTextBox();
            txtOgrSoyad = new TextBox();
            labelSoyad = new Label();
            txtOgrMail = new TextBox();
            label7 = new Label();
            label6 = new Label();
            txtVeliAdSoyad = new TextBox();
            label9 = new Label();
            label10 = new Label();
            label8 = new Label();
            txtOgrAd = new TextBox();
            label12 = new Label();
            label13 = new Label();
            txtOgrID = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.Teal;
            btnGuncelle.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGuncelle.Location = new Point(167, 518);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(118, 43);
            btnGuncelle.TabIndex = 30;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // rchAdres
            // 
            rchAdres.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            rchAdres.Location = new Point(167, 428);
            rchAdres.Name = "rchAdres";
            rchAdres.Size = new Size(345, 70);
            rchAdres.TabIndex = 29;
            rchAdres.Text = "";
            // 
            // cmbOdaNo
            // 
            cmbOdaNo.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbOdaNo.FormattingEnabled = true;
            cmbOdaNo.Location = new Point(167, 318);
            cmbOdaNo.Name = "cmbOdaNo";
            cmbOdaNo.Size = new Size(345, 32);
            cmbOdaNo.TabIndex = 28;
            // 
            // cmbBolum
            // 
            cmbBolum.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbBolum.FormattingEnabled = true;
            cmbBolum.Location = new Point(167, 251);
            cmbBolum.Name = "cmbBolum";
            cmbBolum.Size = new Size(345, 32);
            cmbBolum.TabIndex = 27;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label4.Location = new Point(27, 251);
            label4.Name = "label4";
            label4.Size = new Size(70, 25);
            label4.TabIndex = 26;
            label4.Text = "Bölüm:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label5.Location = new Point(27, 218);
            label5.Name = "label5";
            label5.Size = new Size(127, 25);
            label5.TabIndex = 25;
            label5.Text = "Doğum Tarihi:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label3.Location = new Point(27, 185);
            label3.Name = "label3";
            label3.Size = new Size(77, 25);
            label3.TabIndex = 24;
            label3.Text = "Telefon:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label2.Location = new Point(27, 152);
            label2.Name = "label2";
            label2.Size = new Size(36, 25);
            label2.TabIndex = 23;
            label2.Text = "TC:";
            // 
            // mskDogum
            // 
            mskDogum.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            mskDogum.Location = new Point(167, 218);
            mskDogum.Mask = "00/00/0000";
            mskDogum.Name = "mskDogum";
            mskDogum.Size = new Size(345, 30);
            mskDogum.TabIndex = 21;
            mskDogum.ValidatingType = typeof(DateTime);
            // 
            // mskVeliTel
            // 
            mskVeliTel.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            mskVeliTel.Location = new Point(167, 392);
            mskVeliTel.Mask = "(999) 000-0000";
            mskVeliTel.Name = "mskVeliTel";
            mskVeliTel.Size = new Size(345, 30);
            mskVeliTel.TabIndex = 22;
            // 
            // mskOgrTel
            // 
            mskOgrTel.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            mskOgrTel.Location = new Point(167, 185);
            mskOgrTel.Mask = "(999) 000-0000";
            mskOgrTel.Name = "mskOgrTel";
            mskOgrTel.Size = new Size(345, 30);
            mskOgrTel.TabIndex = 20;
            // 
            // mskTc
            // 
            mskTc.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            mskTc.Location = new Point(167, 152);
            mskTc.Mask = "00000000000";
            mskTc.Name = "mskTc";
            mskTc.Size = new Size(345, 30);
            mskTc.TabIndex = 19;
            mskTc.ValidatingType = typeof(int);
            // 
            // txtOgrSoyad
            // 
            txtOgrSoyad.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtOgrSoyad.Location = new Point(167, 119);
            txtOgrSoyad.Name = "txtOgrSoyad";
            txtOgrSoyad.Size = new Size(345, 30);
            txtOgrSoyad.TabIndex = 17;
            // 
            // labelSoyad
            // 
            labelSoyad.AutoSize = true;
            labelSoyad.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            labelSoyad.Location = new Point(27, 119);
            labelSoyad.Name = "labelSoyad";
            labelSoyad.Size = new Size(110, 25);
            labelSoyad.TabIndex = 14;
            labelSoyad.Text = "Öğrenci Ad:";
            // 
            // txtOgrMail
            // 
            txtOgrMail.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtOgrMail.Location = new Point(167, 285);
            txtOgrMail.Name = "txtOgrMail";
            txtOgrMail.Size = new Size(345, 30);
            txtOgrMail.TabIndex = 16;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label7.Location = new Point(27, 318);
            label7.Name = "label7";
            label7.Size = new Size(80, 25);
            label7.TabIndex = 13;
            label7.Text = "Oda No:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label6.Location = new Point(27, 285);
            label6.Name = "label6";
            label6.Size = new Size(52, 25);
            label6.TabIndex = 12;
            label6.Text = "Mail:";
            // 
            // txtVeliAdSoyad
            // 
            txtVeliAdSoyad.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtVeliAdSoyad.Location = new Point(167, 359);
            txtVeliAdSoyad.Name = "txtVeliAdSoyad";
            txtVeliAdSoyad.Size = new Size(345, 30);
            txtVeliAdSoyad.TabIndex = 15;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label9.Location = new Point(23, 425);
            label9.Name = "label9";
            label9.Size = new Size(64, 25);
            label9.TabIndex = 11;
            label9.Text = "Adres:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label10.Location = new Point(23, 392);
            label10.Name = "label10";
            label10.Size = new Size(113, 25);
            label10.TabIndex = 10;
            label10.Text = "Veli Telefon:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label8.Location = new Point(27, 359);
            label8.Name = "label8";
            label8.Size = new Size(130, 25);
            label8.TabIndex = 9;
            label8.Text = "Veli Ad Soyad:";
            // 
            // txtOgrAd
            // 
            txtOgrAd.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtOgrAd.Location = new Point(167, 86);
            txtOgrAd.Name = "txtOgrAd";
            txtOgrAd.Size = new Size(345, 30);
            txtOgrAd.TabIndex = 18;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label12.Location = new Point(27, 86);
            label12.Name = "label12";
            label12.Size = new Size(110, 25);
            label12.TabIndex = 8;
            label12.Text = "Öğrenci Ad:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label13.Location = new Point(27, 50);
            label13.Name = "label13";
            label13.Size = new Size(103, 25);
            label13.TabIndex = 8;
            label13.Text = "Öğrenci id:";
            // 
            // txtOgrID
            // 
            txtOgrID.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtOgrID.Location = new Point(167, 50);
            txtOgrID.Name = "txtOgrID";
            txtOgrID.Size = new Size(345, 30);
            txtOgrID.TabIndex = 18;
            // 
            // button1
            // 
            button1.BackColor = Color.Teal;
            button1.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.Location = new Point(394, 518);
            button1.Name = "button1";
            button1.Size = new Size(118, 43);
            button1.TabIndex = 31;
            button1.Text = "Sil";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // FrmOgrDuzenle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSeaGreen;
            ClientSize = new Size(564, 592);
            Controls.Add(button1);
            Controls.Add(btnGuncelle);
            Controls.Add(rchAdres);
            Controls.Add(cmbOdaNo);
            Controls.Add(cmbBolum);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(mskDogum);
            Controls.Add(mskVeliTel);
            Controls.Add(mskOgrTel);
            Controls.Add(mskTc);
            Controls.Add(txtOgrSoyad);
            Controls.Add(labelSoyad);
            Controls.Add(txtOgrMail);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtVeliAdSoyad);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(label8);
            Controls.Add(txtOgrID);
            Controls.Add(label13);
            Controls.Add(txtOgrAd);
            Controls.Add(label12);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmOgrDuzenle";
            Text = "Öğrenci Düzenle";
            Load += FrmOgrDuzenle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnGuncelle;
        private RichTextBox rchAdres;
        private ComboBox cmbOdaNo;
        private ComboBox cmbBolum;
        private Label label4;
        private Label label5;
        private Label label3;
        private Label label2;
        private MaskedTextBox mskDogum;
        private MaskedTextBox mskVeliTel;
        private MaskedTextBox mskOgrTel;
        private MaskedTextBox mskTc;
        private TextBox txtOgrSoyad;
        private Label labelSoyad;
        private TextBox txtOgrMail;
        private Label label7;
        private Label label6;
        private TextBox txtVeliAdSoyad;
        private Label label9;
        private Label label10;
        private Label label8;
        private TextBox txtOgrAd;
        private Label label12;
        private Label label13;
        private TextBox txtOgrID;
        private Button button1;
    }
}