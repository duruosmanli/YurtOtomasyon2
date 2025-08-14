namespace YurtOtomasyon2
{
    partial class FrmAnaForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAnaForm));
            menuStrip1 = new MenuStrip();
            öğrencilerToolStripMenuItem = new ToolStripMenuItem();
            öğrencİEkleToolStripMenuItem = new ToolStripMenuItem();
            öğrenciListesiToolStripMenuItem = new ToolStripMenuItem();
            öğrenciDüzenleToolStripMenuItem = new ToolStripMenuItem();
            bölümlerToolStripMenuItem = new ToolStripMenuItem();
            bölümEkleToolStripMenuItem = new ToolStripMenuItem();
            bölümDüzenleToolStripMenuItem = new ToolStripMenuItem();
            ödemelerToolStripMenuItem = new ToolStripMenuItem();
            ödemeAlToolStripMenuItem = new ToolStripMenuItem();
            giderlerToolStripMenuItem = new ToolStripMenuItem();
            giderEkleToolStripMenuItem = new ToolStripMenuItem();
            istatistiklerToolStripMenuItem = new ToolStripMenuItem();
            gelirİstatistikleriToolStripMenuItem = new ToolStripMenuItem();
            yöneticiToolStripMenuItem = new ToolStripMenuItem();
            şifreİşlemleriToolStripMenuItem = new ToolStripMenuItem();
            personelDüzenleToolStripMenuItem = new ToolStripMenuItem();
            notEkleToolStripMenuItem = new ToolStripMenuItem();
            dataGridView2 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { öğrencilerToolStripMenuItem, bölümlerToolStripMenuItem, ödemelerToolStripMenuItem, giderlerToolStripMenuItem, istatistiklerToolStripMenuItem, yöneticiToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(899, 29);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // öğrencilerToolStripMenuItem
            // 
            öğrencilerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { öğrencİEkleToolStripMenuItem, öğrenciListesiToolStripMenuItem, öğrenciDüzenleToolStripMenuItem });
            öğrencilerToolStripMenuItem.Name = "öğrencilerToolStripMenuItem";
            öğrencilerToolStripMenuItem.Size = new Size(107, 25);
            öğrencilerToolStripMenuItem.Text = "Öğrenciler";
            // 
            // öğrencİEkleToolStripMenuItem
            // 
            öğrencİEkleToolStripMenuItem.Name = "öğrencİEkleToolStripMenuItem";
            öğrencİEkleToolStripMenuItem.Size = new Size(226, 26);
            öğrencİEkleToolStripMenuItem.Text = "Öğrenci Ekle";
            öğrencİEkleToolStripMenuItem.Click += öğrencİEkleToolStripMenuItem_Click;
            // 
            // öğrenciListesiToolStripMenuItem
            // 
            öğrenciListesiToolStripMenuItem.Name = "öğrenciListesiToolStripMenuItem";
            öğrenciListesiToolStripMenuItem.Size = new Size(226, 26);
            öğrenciListesiToolStripMenuItem.Text = "Öğrenci Listesi";
            öğrenciListesiToolStripMenuItem.Click += öğrenciListesiToolStripMenuItem_Click;
            // 
            // öğrenciDüzenleToolStripMenuItem
            // 
            öğrenciDüzenleToolStripMenuItem.Name = "öğrenciDüzenleToolStripMenuItem";
            öğrenciDüzenleToolStripMenuItem.Size = new Size(226, 26);
            öğrenciDüzenleToolStripMenuItem.Text = "Öğrenci Düzenle";
            öğrenciDüzenleToolStripMenuItem.Click += öğrenciDüzenleToolStripMenuItem_Click;
            // 
            // bölümlerToolStripMenuItem
            // 
            bölümlerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { bölümEkleToolStripMenuItem, bölümDüzenleToolStripMenuItem });
            bölümlerToolStripMenuItem.Name = "bölümlerToolStripMenuItem";
            bölümlerToolStripMenuItem.Size = new Size(99, 25);
            bölümlerToolStripMenuItem.Text = "Bölümler";
            // 
            // bölümEkleToolStripMenuItem
            // 
            bölümEkleToolStripMenuItem.Name = "bölümEkleToolStripMenuItem";
            bölümEkleToolStripMenuItem.Size = new Size(218, 26);
            bölümEkleToolStripMenuItem.Text = "Bölüm Ekle";
            bölümEkleToolStripMenuItem.Click += bölümEkleToolStripMenuItem_Click;
            // 
            // bölümDüzenleToolStripMenuItem
            // 
            bölümDüzenleToolStripMenuItem.Name = "bölümDüzenleToolStripMenuItem";
            bölümDüzenleToolStripMenuItem.Size = new Size(218, 26);
            bölümDüzenleToolStripMenuItem.Text = "Bölüm Düzenle";
            bölümDüzenleToolStripMenuItem.Click += bölümDüzenleToolStripMenuItem_Click;
            // 
            // ödemelerToolStripMenuItem
            // 
            ödemelerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ödemeAlToolStripMenuItem });
            ödemelerToolStripMenuItem.Name = "ödemelerToolStripMenuItem";
            ödemelerToolStripMenuItem.Size = new Size(102, 25);
            ödemelerToolStripMenuItem.Text = "Ödemeler";
            // 
            // ödemeAlToolStripMenuItem
            // 
            ödemeAlToolStripMenuItem.Name = "ödemeAlToolStripMenuItem";
            ödemeAlToolStripMenuItem.Size = new Size(172, 26);
            ödemeAlToolStripMenuItem.Text = "Ödeme Al";
            ödemeAlToolStripMenuItem.Click += ödemeAlToolStripMenuItem_Click;
            // 
            // giderlerToolStripMenuItem
            // 
            giderlerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { giderEkleToolStripMenuItem });
            giderlerToolStripMenuItem.Name = "giderlerToolStripMenuItem";
            giderlerToolStripMenuItem.Size = new Size(68, 25);
            giderlerToolStripMenuItem.Text = "Gider";
            // 
            // giderEkleToolStripMenuItem
            // 
            giderEkleToolStripMenuItem.Name = "giderEkleToolStripMenuItem";
            giderEkleToolStripMenuItem.Size = new Size(178, 26);
            giderEkleToolStripMenuItem.Text = "Gider Ekle";
            giderEkleToolStripMenuItem.Click += giderEkleToolStripMenuItem_Click;
            // 
            // istatistiklerToolStripMenuItem
            // 
            istatistiklerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gelirİstatistikleriToolStripMenuItem });
            istatistiklerToolStripMenuItem.Name = "istatistiklerToolStripMenuItem";
            istatistiklerToolStripMenuItem.Size = new Size(63, 25);
            istatistiklerToolStripMenuItem.Text = "Gelir";
            istatistiklerToolStripMenuItem.Click += istatistiklerToolStripMenuItem_Click;
            // 
            // gelirİstatistikleriToolStripMenuItem
            // 
            gelirİstatistikleriToolStripMenuItem.Name = "gelirİstatistikleriToolStripMenuItem";
            gelirİstatistikleriToolStripMenuItem.Size = new Size(201, 26);
            gelirİstatistikleriToolStripMenuItem.Text = "Gelir Tablosu";
            gelirİstatistikleriToolStripMenuItem.Click += gelirİstatistikleriToolStripMenuItem_Click;
            // 
            // yöneticiToolStripMenuItem
            // 
            yöneticiToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { şifreİşlemleriToolStripMenuItem, personelDüzenleToolStripMenuItem, notEkleToolStripMenuItem });
            yöneticiToolStripMenuItem.Name = "yöneticiToolStripMenuItem";
            yöneticiToolStripMenuItem.Size = new Size(89, 25);
            yöneticiToolStripMenuItem.Text = "Yönetici";
            // 
            // şifreİşlemleriToolStripMenuItem
            // 
            şifreİşlemleriToolStripMenuItem.Name = "şifreİşlemleriToolStripMenuItem";
            şifreİşlemleriToolStripMenuItem.Size = new Size(234, 26);
            şifreİşlemleriToolStripMenuItem.Text = "Şifre İşlemleri";
            şifreİşlemleriToolStripMenuItem.Click += şifreİşlemleriToolStripMenuItem_Click;
            // 
            // personelDüzenleToolStripMenuItem
            // 
            personelDüzenleToolStripMenuItem.Name = "personelDüzenleToolStripMenuItem";
            personelDüzenleToolStripMenuItem.Size = new Size(234, 26);
            personelDüzenleToolStripMenuItem.Text = "Personel Düzenle";
            personelDüzenleToolStripMenuItem.Click += personelDüzenleToolStripMenuItem_Click;
            // 
            // notEkleToolStripMenuItem
            // 
            notEkleToolStripMenuItem.Name = "notEkleToolStripMenuItem";
            notEkleToolStripMenuItem.Size = new Size(234, 26);
            notEkleToolStripMenuItem.Text = "Not Ekle";
            notEkleToolStripMenuItem.Click += notEkleToolStripMenuItem_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(12, 122);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(570, 316);
            dataGridView2.TabIndex = 1;
            dataGridView2.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 12F);
            label1.Location = new Point(615, 132);
            label1.Name = "label1";
            label1.Size = new Size(62, 24);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 12F);
            label2.Location = new Point(675, 178);
            label2.Name = "label2";
            label2.Size = new Size(64, 24);
            label2.TabIndex = 3;
            label2.Text = "label2";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // FrmAnaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSeaGreen;
            ClientSize = new Size(899, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView2);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAnaForm";
            Text = "Ana Sayfa";
            Load += FrmAnaForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem öğrencilerToolStripMenuItem;
        private ToolStripMenuItem öğrencİEkleToolStripMenuItem;
        private ToolStripMenuItem öğrenciListesiToolStripMenuItem;
        private ToolStripMenuItem bölümlerToolStripMenuItem;
        private ToolStripMenuItem bölümEkleToolStripMenuItem;
        private ToolStripMenuItem bölümDüzenleToolStripMenuItem;
        private ToolStripMenuItem ödemelerToolStripMenuItem;
        private ToolStripMenuItem ödemeAlToolStripMenuItem;
        private ToolStripMenuItem giderlerToolStripMenuItem;
        private ToolStripMenuItem giderEkleToolStripMenuItem;
        private ToolStripMenuItem istatistiklerToolStripMenuItem;
        private ToolStripMenuItem gelirİstatistikleriToolStripMenuItem;
        private ToolStripMenuItem yöneticiToolStripMenuItem;
        private ToolStripMenuItem şifreİşlemleriToolStripMenuItem;
        private ToolStripMenuItem personelDüzenleToolStripMenuItem;
        private DataGridView dataGridView2;
        private Label label1;
        private Label label2;
        private System.Windows.Forms.Timer timer1;
        private ToolStripMenuItem öğrenciDüzenleToolStripMenuItem;
        private ToolStripMenuItem notEkleToolStripMenuItem;
    }
}