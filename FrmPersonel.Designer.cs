namespace YurtOtomasyon2
{
    partial class FrmPersonel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPersonel));
            txtPersID = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtPersAd = new TextBox();
            label3 = new Label();
            txtPersGorev = new TextBox();
            btnKaydetP = new Button();
            btnSilP = new Button();
            btnGuncelP = new Button();
            dataGridView7 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView7).BeginInit();
            SuspendLayout();
            // 
            // txtPersID
            // 
            txtPersID.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtPersID.Location = new Point(155, 33);
            txtPersID.Name = "txtPersID";
            txtPersID.Size = new Size(255, 30);
            txtPersID.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 33);
            label1.Name = "label1";
            label1.Size = new Size(84, 20);
            label1.TabIndex = 2;
            label1.Text = "Personel id:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(49, 87);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 2;
            label2.Text = "Personel Ad:";
            // 
            // txtPersAd
            // 
            txtPersAd.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtPersAd.Location = new Point(155, 87);
            txtPersAd.Name = "txtPersAd";
            txtPersAd.Size = new Size(255, 30);
            txtPersAd.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(49, 141);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.No;
            label3.Size = new Size(48, 20);
            label3.TabIndex = 2;
            label3.Text = "Görev";
            // 
            // txtPersGorev
            // 
            txtPersGorev.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtPersGorev.Location = new Point(155, 141);
            txtPersGorev.Name = "txtPersGorev";
            txtPersGorev.Size = new Size(255, 30);
            txtPersGorev.TabIndex = 3;
            // 
            // btnKaydetP
            // 
            btnKaydetP.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydetP.Location = new Point(107, 203);
            btnKaydetP.Name = "btnKaydetP";
            btnKaydetP.Size = new Size(99, 40);
            btnKaydetP.TabIndex = 4;
            btnKaydetP.Text = "Kaydet";
            btnKaydetP.UseVisualStyleBackColor = true;
            btnKaydetP.Click += btnKaydetP_Click;
            // 
            // btnSilP
            // 
            btnSilP.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSilP.Location = new Point(212, 203);
            btnSilP.Name = "btnSilP";
            btnSilP.Size = new Size(99, 40);
            btnSilP.TabIndex = 5;
            btnSilP.Text = "Sil";
            btnSilP.UseVisualStyleBackColor = true;
            btnSilP.Click += btnSilP_Click;
            // 
            // btnGuncelP
            // 
            btnGuncelP.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGuncelP.Location = new Point(317, 203);
            btnGuncelP.Name = "btnGuncelP";
            btnGuncelP.Size = new Size(93, 40);
            btnGuncelP.TabIndex = 6;
            btnGuncelP.Text = "Güncelle";
            btnGuncelP.UseVisualStyleBackColor = true;
            btnGuncelP.Click += btnGuncelP_Click;
            // 
            // dataGridView7
            // 
            dataGridView7.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView7.Location = new Point(6, 285);
            dataGridView7.Name = "dataGridView7";
            dataGridView7.RowHeadersWidth = 51;
            dataGridView7.Size = new Size(449, 278);
            dataGridView7.TabIndex = 7;
            dataGridView7.CellClick += dataGridView7_CellClick;
            dataGridView7.CellContentClick += dataGridView7_CellContentClick;
            // 
            // FrmPersonel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(255, 192, 255);
            ClientSize = new Size(465, 575);
            Controls.Add(dataGridView7);
            Controls.Add(btnGuncelP);
            Controls.Add(btnSilP);
            Controls.Add(btnKaydetP);
            Controls.Add(txtPersGorev);
            Controls.Add(label3);
            Controls.Add(txtPersAd);
            Controls.Add(label2);
            Controls.Add(txtPersID);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPersonel";
            Text = "Personel";
            Load += FrmPersonel_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView7).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPersID;
        private Label label1;
        private Label label2;
        private TextBox txtPersAd;
        private Label label3;
        private TextBox txtPersGorev;
        private Button btnKaydetP;
        private Button btnSilP;
        private Button btnGuncelP;
        private DataGridView dataGridView7;
    }
}