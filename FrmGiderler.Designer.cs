namespace YurtOtomasyon2
{
    partial class FrmGiderler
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
            label1 = new Label();
            txtElektrik = new TextBox();
            label2 = new Label();
            txtSu = new TextBox();
            label3 = new Label();
            txtDogal = new TextBox();
            label4 = new Label();
            txtNet = new TextBox();
            label5 = new Label();
            txtGida = new TextBox();
            label6 = new Label();
            txtPersonel = new TextBox();
            label7 = new Label();
            txtDiger = new TextBox();
            btnKaydetGider = new Button();
            dataGridView5 = new DataGridView();
            label8 = new Label();
            btnGuncel2 = new Button();
            label9 = new Label();
            txtGiderId = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView5).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 78);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 0;
            label1.Text = "Elektrik";
            // 
            // txtElektrik
            // 
            txtElektrik.Location = new Point(103, 75);
            txtElektrik.Name = "txtElektrik";
            txtElektrik.Size = new Size(167, 27);
            txtElektrik.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 111);
            label2.Name = "label2";
            label2.Size = new Size(25, 20);
            label2.TabIndex = 0;
            label2.Text = "Su";
            // 
            // txtSu
            // 
            txtSu.Location = new Point(103, 108);
            txtSu.Name = "txtSu";
            txtSu.Size = new Size(167, 27);
            txtSu.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 144);
            label3.Name = "label3";
            label3.Size = new Size(74, 20);
            label3.TabIndex = 0;
            label3.Text = "Doğalgaz";
            // 
            // txtDogal
            // 
            txtDogal.Location = new Point(103, 141);
            txtDogal.Name = "txtDogal";
            txtDogal.Size = new Size(167, 27);
            txtDogal.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 177);
            label4.Name = "label4";
            label4.Size = new Size(60, 20);
            label4.TabIndex = 0;
            label4.Text = "İnternet";
            // 
            // txtNet
            // 
            txtNet.Location = new Point(103, 174);
            txtNet.Name = "txtNet";
            txtNet.Size = new Size(167, 27);
            txtNet.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 210);
            label5.Name = "label5";
            label5.Size = new Size(40, 20);
            label5.TabIndex = 0;
            label5.Text = "Gıda";
            // 
            // txtGida
            // 
            txtGida.Location = new Point(103, 207);
            txtGida.Name = "txtGida";
            txtGida.Size = new Size(167, 27);
            txtGida.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(26, 243);
            label6.Name = "label6";
            label6.Size = new Size(64, 20);
            label6.TabIndex = 0;
            label6.Text = "Personel";
            // 
            // txtPersonel
            // 
            txtPersonel.Location = new Point(103, 240);
            txtPersonel.Name = "txtPersonel";
            txtPersonel.Size = new Size(167, 27);
            txtPersonel.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(26, 276);
            label7.Name = "label7";
            label7.Size = new Size(46, 20);
            label7.TabIndex = 0;
            label7.Text = "Diğer";
            // 
            // txtDiger
            // 
            txtDiger.Location = new Point(103, 273);
            txtDiger.Name = "txtDiger";
            txtDiger.Size = new Size(167, 27);
            txtDiger.TabIndex = 8;
            // 
            // btnKaydetGider
            // 
            btnKaydetGider.Font = new Font("Georgia", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydetGider.Location = new Point(150, 318);
            btnKaydetGider.Name = "btnKaydetGider";
            btnKaydetGider.Size = new Size(120, 29);
            btnKaydetGider.TabIndex = 9;
            btnKaydetGider.Text = "Kaydet";
            btnKaydetGider.UseVisualStyleBackColor = true;
            btnKaydetGider.Click += btnKaydetGider_Click;
            // 
            // dataGridView5
            // 
            dataGridView5.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView5.Location = new Point(276, 12);
            dataGridView5.Name = "dataGridView5";
            dataGridView5.RowHeadersWidth = 51;
            dataGridView5.Size = new Size(914, 428);
            dataGridView5.TabIndex = 11;
            dataGridView5.CellClick += dataGridView5_CellClick;
            dataGridView5.CellContentClick += dataGridView5_CellContentClick;
            // 
            // label8
            // 
            label8.Location = new Point(0, 0);
            label8.Name = "label8";
            label8.Size = new Size(100, 23);
            label8.TabIndex = 6;
            // 
            // btnGuncel2
            // 
            btnGuncel2.Font = new Font("Georgia", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGuncel2.Location = new Point(150, 368);
            btnGuncel2.Name = "btnGuncel2";
            btnGuncel2.Size = new Size(120, 29);
            btnGuncel2.TabIndex = 10;
            btnGuncel2.Text = "Güncelle";
            btnGuncel2.UseVisualStyleBackColor = true;
            btnGuncel2.Click += btnGuncel2_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(27, 49);
            label9.Name = "label9";
            label9.Size = new Size(24, 20);
            label9.TabIndex = 0;
            label9.Text = "ID";
            // 
            // txtGiderId
            // 
            txtGiderId.Location = new Point(103, 43);
            txtGiderId.Name = "txtGiderId";
            txtGiderId.Size = new Size(167, 27);
            txtGiderId.TabIndex = 1;
            // 
            // FrmGiderler
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 255);
            ClientSize = new Size(1193, 451);
            Controls.Add(btnGuncel2);
            Controls.Add(dataGridView5);
            Controls.Add(btnKaydetGider);
            Controls.Add(txtDiger);
            Controls.Add(label7);
            Controls.Add(txtPersonel);
            Controls.Add(label6);
            Controls.Add(txtGida);
            Controls.Add(label5);
            Controls.Add(txtNet);
            Controls.Add(label4);
            Controls.Add(txtDogal);
            Controls.Add(label3);
            Controls.Add(txtSu);
            Controls.Add(label2);
            Controls.Add(label8);
            Controls.Add(txtGiderId);
            Controls.Add(label9);
            Controls.Add(txtElektrik);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmGiderler";
            Text = "Giderler";
            Load += FrmGiderler_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtElektrik;
        private Label label2;
        private TextBox txtSu;
        private Label label3;
        private TextBox txtDogal;
        private Label label4;
        private TextBox txtNet;
        private Label label5;
        private TextBox txtGida;
        private Label label6;
        private TextBox txtPersonel;
        private Label label7;
        private TextBox txtDiger;
        private Button btnKaydetGider;
        private DataGridView dataGridView5;
        private Label label8;
        private Button btnGuncel2;
        private Label label9;
        private TextBox txtGiderId;
    }
}