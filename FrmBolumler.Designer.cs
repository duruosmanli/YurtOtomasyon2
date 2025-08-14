namespace YurtOtomasyon2
{
    partial class FrmBolumler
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmBolumler));
            pcbBolumEkle = new PictureBox();
            pcbBolumSil = new PictureBox();
            pcbBolumDüzenle = new PictureBox();
            label1 = new Label();
            txtBolumID = new TextBox();
            label2 = new Label();
            txtBolumAd = new TextBox();
            frmOgrKayitBindingSource = new BindingSource(components);
            dataGridViewBindingSource = new BindingSource(components);
            dataGridView1 = new DataGridView();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)pcbBolumEkle).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbBolumSil).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbBolumDüzenle).BeginInit();
            ((System.ComponentModel.ISupportInitialize)frmOgrKayitBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // pcbBolumEkle
            // 
            pcbBolumEkle.Image = Properties.Resources.plus_button__2_;
            pcbBolumEkle.Location = new Point(477, 42);
            pcbBolumEkle.Name = "pcbBolumEkle";
            pcbBolumEkle.Size = new Size(49, 53);
            pcbBolumEkle.SizeMode = PictureBoxSizeMode.Zoom;
            pcbBolumEkle.TabIndex = 0;
            pcbBolumEkle.TabStop = false;
            toolTip1.SetToolTip(pcbBolumEkle, "Bölüm Ekle");
            pcbBolumEkle.Click += pcbBolumEkle_Click_1;
            // 
            // pcbBolumSil
            // 
            pcbBolumSil.Image = (Image)resources.GetObject("pcbBolumSil.Image");
            pcbBolumSil.Location = new Point(532, 42);
            pcbBolumSil.Name = "pcbBolumSil";
            pcbBolumSil.Size = new Size(49, 53);
            pcbBolumSil.SizeMode = PictureBoxSizeMode.Zoom;
            pcbBolumSil.TabIndex = 0;
            pcbBolumSil.TabStop = false;
            toolTip1.SetToolTip(pcbBolumSil, "Bölüm Sil");
            pcbBolumSil.Click += pcbBolumSil_Click;
            // 
            // pcbBolumDüzenle
            // 
            pcbBolumDüzenle.Image = (Image)resources.GetObject("pcbBolumDüzenle.Image");
            pcbBolumDüzenle.Location = new Point(587, 42);
            pcbBolumDüzenle.Name = "pcbBolumDüzenle";
            pcbBolumDüzenle.Size = new Size(49, 53);
            pcbBolumDüzenle.SizeMode = PictureBoxSizeMode.Zoom;
            pcbBolumDüzenle.TabIndex = 0;
            pcbBolumDüzenle.TabStop = false;
            toolTip1.SetToolTip(pcbBolumDüzenle, "Güncelle");
            pcbBolumDüzenle.Click += pcbBolumDüzenle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(19, 42);
            label1.Name = "label1";
            label1.Size = new Size(102, 21);
            label1.TabIndex = 1;
            label1.Text = "Bölüm id:";
            // 
            // txtBolumID
            // 
            txtBolumID.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtBolumID.Location = new Point(131, 37);
            txtBolumID.Name = "txtBolumID";
            txtBolumID.Size = new Size(304, 30);
            txtBolumID.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(19, 99);
            label2.Name = "label2";
            label2.Size = new Size(107, 21);
            label2.TabIndex = 1;
            label2.Text = "Bölüm ad:";
            // 
            // txtBolumAd
            // 
            txtBolumAd.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtBolumAd.Location = new Point(131, 94);
            txtBolumAd.Name = "txtBolumAd";
            txtBolumAd.Size = new Size(304, 30);
            txtBolumAd.TabIndex = 2;
            // 
            // frmOgrKayitBindingSource
            // 
            frmOgrKayitBindingSource.DataSource = typeof(FrmOgrKayit);
            // 
            // dataGridViewBindingSource
            // 
            dataGridViewBindingSource.DataSource = typeof(DataGridView);
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(1, 174);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(688, 297);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellClick += dataGridView1_CellContentClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // FrmBolumler
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSeaGreen;
            ClientSize = new Size(691, 512);
            Controls.Add(dataGridView1);
            Controls.Add(txtBolumAd);
            Controls.Add(label2);
            Controls.Add(txtBolumID);
            Controls.Add(label1);
            Controls.Add(pcbBolumDüzenle);
            Controls.Add(pcbBolumSil);
            Controls.Add(pcbBolumEkle);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmBolumler";
            Text = "FrmBolumler";
            Load += FrmBolumler_Load;
            ((System.ComponentModel.ISupportInitialize)pcbBolumEkle).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbBolumSil).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbBolumDüzenle).EndInit();
            ((System.ComponentModel.ISupportInitialize)frmOgrKayitBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pcbBolumEkle;
        private PictureBox pcbBolumSil;
        private PictureBox pcbBolumDüzenle;
        private Label label1;
        private TextBox txtBolumID;
        private Label label2;
        private TextBox txtBolumAd;
        private BindingSource frmOgrKayitBindingSource;
        private BindingSource dataGridViewBindingSource;
        private DataGridView dataGridView1;
        private ToolTip toolTip1;
    }
}