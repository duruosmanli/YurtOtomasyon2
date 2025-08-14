namespace YurtOtomasyon2
{
    partial class FrmOgrKayit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmOgrKayit));
            label1 = new Label();
            txtOgrAd = new TextBox();
            labelSoyad = new Label();
            txtOgrSoyad = new TextBox();
            mskTc = new MaskedTextBox();
            label2 = new Label();
            mskOgrTel = new MaskedTextBox();
            label3 = new Label();
            label4 = new Label();
            cmbBolum = new ComboBox();
            mskDogum = new MaskedTextBox();
            label5 = new Label();
            label6 = new Label();
            txtOgrMail = new TextBox();
            cmbOdaNo = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            txtVeliAdSoyad = new TextBox();
            mskVeliTel = new MaskedTextBox();
            label10 = new Label();
            label9 = new Label();
            rchAdres = new RichTextBox();
            btnKaydet = new Button();
            label11 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 25);
            label1.Name = "label1";
            label1.Size = new Size(87, 20);
            label1.TabIndex = 0;
            label1.Text = "Öğrenci Ad:";
            // 
            // txtOgrAd
            // 
            txtOgrAd.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtOgrAd.Location = new Point(141, 25);
            txtOgrAd.Name = "txtOgrAd";
            txtOgrAd.Size = new Size(345, 30);
            txtOgrAd.TabIndex = 1;
            txtOgrAd.TextChanged += txtOgrAd_TextChanged;
            // 
            // labelSoyad
            // 
            labelSoyad.AutoSize = true;
            labelSoyad.Location = new Point(35, 58);
            labelSoyad.Name = "labelSoyad";
            labelSoyad.Size = new Size(109, 20);
            labelSoyad.TabIndex = 0;
            labelSoyad.Text = "Öğrenci Soyad:";
            // 
            // txtOgrSoyad
            // 
            txtOgrSoyad.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtOgrSoyad.Location = new Point(141, 58);
            txtOgrSoyad.Name = "txtOgrSoyad";
            txtOgrSoyad.Size = new Size(345, 30);
            txtOgrSoyad.TabIndex = 2;
            // 
            // mskTc
            // 
            mskTc.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            mskTc.Location = new Point(141, 91);
            mskTc.Mask = "00000000000";
            mskTc.Name = "mskTc";
            mskTc.Size = new Size(345, 30);
            mskTc.TabIndex = 3;
            mskTc.ValidatingType = typeof(int);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 91);
            label2.Name = "label2";
            label2.Size = new Size(28, 20);
            label2.TabIndex = 3;
            label2.Text = "TC:";
            // 
            // mskOgrTel
            // 
            mskOgrTel.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            mskOgrTel.Location = new Point(141, 124);
            mskOgrTel.Mask = "(999) 000-0000";
            mskOgrTel.Name = "mskOgrTel";
            mskOgrTel.Size = new Size(345, 30);
            mskOgrTel.TabIndex = 4;
            mskOgrTel.MaskInputRejected += mskOgrTel_MaskInputRejected;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 124);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 3;
            label3.Text = "Telefon:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(35, 190);
            label4.Name = "label4";
            label4.Size = new Size(55, 20);
            label4.TabIndex = 3;
            label4.Text = "Bölüm:";
            // 
            // cmbBolum
            // 
            cmbBolum.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbBolum.FormattingEnabled = true;
            cmbBolum.Location = new Point(141, 190);
            cmbBolum.Name = "cmbBolum";
            cmbBolum.Size = new Size(345, 32);
            cmbBolum.TabIndex = 6;
            // 
            // mskDogum
            // 
            mskDogum.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            mskDogum.Location = new Point(141, 157);
            mskDogum.Mask = "00/00/0000";
            mskDogum.Name = "mskDogum";
            mskDogum.Size = new Size(345, 30);
            mskDogum.TabIndex = 5;
            mskDogum.ValidatingType = typeof(DateTime);
            mskDogum.MaskInputRejected += mskOgrTel_MaskInputRejected;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(35, 157);
            label5.Name = "label5";
            label5.Size = new Size(101, 20);
            label5.TabIndex = 3;
            label5.Text = "Doğum Tarihi:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(35, 224);
            label6.Name = "label6";
            label6.Size = new Size(41, 20);
            label6.TabIndex = 0;
            label6.Text = "Mail:";
            // 
            // txtOgrMail
            // 
            txtOgrMail.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtOgrMail.Location = new Point(141, 224);
            txtOgrMail.Name = "txtOgrMail";
            txtOgrMail.Size = new Size(345, 30);
            txtOgrMail.TabIndex = 7;
            txtOgrMail.TextChanged += txtOgrMail_TextChanged;
            // 
            // cmbOdaNo
            // 
            cmbOdaNo.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbOdaNo.FormattingEnabled = true;
            cmbOdaNo.Location = new Point(141, 257);
            cmbOdaNo.Name = "cmbOdaNo";
            cmbOdaNo.Size = new Size(345, 32);
            cmbOdaNo.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(35, 257);
            label7.Name = "label7";
            label7.Size = new Size(64, 20);
            label7.TabIndex = 0;
            label7.Text = "Oda No:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(35, 298);
            label8.Name = "label8";
            label8.Size = new Size(104, 20);
            label8.TabIndex = 0;
            label8.Text = "Veli Ad Soyad:";
            // 
            // txtVeliAdSoyad
            // 
            txtVeliAdSoyad.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtVeliAdSoyad.Location = new Point(141, 298);
            txtVeliAdSoyad.Name = "txtVeliAdSoyad";
            txtVeliAdSoyad.Size = new Size(345, 30);
            txtVeliAdSoyad.TabIndex = 9;
            // 
            // mskVeliTel
            // 
            mskVeliTel.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            mskVeliTel.Location = new Point(141, 331);
            mskVeliTel.Mask = "(999) 000-0000";
            mskVeliTel.Name = "mskVeliTel";
            mskVeliTel.Size = new Size(345, 30);
            mskVeliTel.TabIndex = 10;
            mskVeliTel.MaskInputRejected += mskOgrTel_MaskInputRejected;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(31, 331);
            label10.Name = "label10";
            label10.Size = new Size(89, 20);
            label10.TabIndex = 0;
            label10.Text = "Veli Telefon:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(31, 364);
            label9.Name = "label9";
            label9.Size = new Size(50, 20);
            label9.TabIndex = 0;
            label9.Text = "Adres:";
            // 
            // rchAdres
            // 
            rchAdres.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            rchAdres.Location = new Point(141, 367);
            rchAdres.Name = "rchAdres";
            rchAdres.Size = new Size(345, 70);
            rchAdres.TabIndex = 11;
            rchAdres.Text = "";
            // 
            // btnKaydet
            // 
            btnKaydet.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydet.Location = new Point(368, 443);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(118, 43);
            btnKaydet.TabIndex = 12;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(31, 417);
            label11.Name = "label11";
            label11.Size = new Size(58, 20);
            label11.TabIndex = 7;
            label11.Text = "label11";
            label11.Visible = false;
            label11.Click += label11_Click;
            // 
            // FrmOgrKayit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 192);
            ClientSize = new Size(555, 494);
            Controls.Add(label11);
            Controls.Add(btnKaydet);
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
            Controls.Add(txtOgrAd);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmOgrKayit";
            Text = "FormOgrenci";
            Load += FrmOgrKayit_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtOgrAd;
        private Label labelSoyad;
        private TextBox txtOgrSoyad;
        private MaskedTextBox mskTc;
        private Label label2;
        private MaskedTextBox mskOgrTel;
        private Label label3;
        private Label label4;
        private ComboBox cmbBolum;
        private MaskedTextBox mskDogum;
        private Label label5;
        private Label label6;
        private TextBox txtOgrMail;
        private ComboBox cmbOdaNo;
        private Label label7;
        private Label label8;
        private TextBox txtVeliAdSoyad;
        private MaskedTextBox mskVeliTel;
        private Label label10;
        private Label label9;
        private RichTextBox rchAdres;
        private Button btnKaydet;
        private Label label11;
    }
}
