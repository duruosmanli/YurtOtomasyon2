namespace YurtOtomasyon2
{
    partial class FrmOdemeler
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
            txtOgrID = new TextBox();
            label2 = new Label();
            txtOdenen = new TextBox();
            label3 = new Label();
            txtKalan = new TextBox();
            btnOdemeAl = new Button();
            dataGridView3 = new DataGridView();
            label4 = new Label();
            txtOgrAd = new TextBox();
            label5 = new Label();
            txtOgrSoyad = new TextBox();
            label6 = new Label();
            txtAy = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(9, 16);
            label1.Name = "label1";
            label1.Size = new Size(97, 21);
            label1.TabIndex = 0;
            label1.Text = "Öğrenci id:";
            // 
            // txtOgrID
            // 
            txtOgrID.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtOgrID.Location = new Point(119, 11);
            txtOgrID.Name = "txtOgrID";
            txtOgrID.Size = new Size(269, 30);
            txtOgrID.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(9, 121);
            label2.Name = "label2";
            label2.Size = new Size(79, 21);
            label2.TabIndex = 0;
            label2.Text = "Ödenen:";
            // 
            // txtOdenen
            // 
            txtOdenen.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtOdenen.Location = new Point(119, 116);
            txtOdenen.Name = "txtOdenen";
            txtOdenen.Size = new Size(269, 30);
            txtOdenen.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label3.Location = new Point(9, 161);
            label3.Name = "label3";
            label3.Size = new Size(104, 21);
            label3.TabIndex = 0;
            label3.Text = "Kalan Borç:";
            // 
            // txtKalan
            // 
            txtKalan.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtKalan.Location = new Point(119, 152);
            txtKalan.Name = "txtKalan";
            txtKalan.Size = new Size(269, 30);
            txtKalan.TabIndex = 5;
            // 
            // btnOdemeAl
            // 
            btnOdemeAl.Font = new Font("Georgia", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnOdemeAl.Location = new Point(255, 234);
            btnOdemeAl.Name = "btnOdemeAl";
            btnOdemeAl.Size = new Size(133, 39);
            btnOdemeAl.TabIndex = 7;
            btnOdemeAl.Text = "Ödeme Al";
            btnOdemeAl.UseVisualStyleBackColor = true;
            btnOdemeAl.Click += btnOdemeAl_Click;
            // 
            // dataGridView3
            // 
            dataGridView3.BackgroundColor = Color.FromArgb(192, 192, 255);
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Location = new Point(12, 279);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersWidth = 51;
            dataGridView3.Size = new Size(550, 221);
            dataGridView3.TabIndex = 8;
            dataGridView3.CellClick += dataGridView3_CellClick;
            dataGridView3.CellContentClick += dataGridView3_CellContentClick;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label4.Location = new Point(12, 48);
            label4.Name = "label4";
            label4.Size = new Size(38, 21);
            label4.TabIndex = 0;
            label4.Text = "Ad:";
            // 
            // txtOgrAd
            // 
            txtOgrAd.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtOgrAd.Location = new Point(119, 43);
            txtOgrAd.Name = "txtOgrAd";
            txtOgrAd.Size = new Size(269, 30);
            txtOgrAd.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label5.Location = new Point(9, 84);
            label5.Name = "label5";
            label5.Size = new Size(58, 21);
            label5.TabIndex = 0;
            label5.Text = "Soyad";
            // 
            // txtOgrSoyad
            // 
            txtOgrSoyad.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtOgrSoyad.Location = new Point(119, 79);
            txtOgrSoyad.Name = "txtOgrSoyad";
            txtOgrSoyad.Size = new Size(269, 30);
            txtOgrSoyad.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label6.Location = new Point(9, 197);
            label6.Name = "label6";
            label6.Size = new Size(31, 21);
            label6.TabIndex = 0;
            label6.Text = "Ay";
            // 
            // txtAy
            // 
            txtAy.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtAy.Location = new Point(119, 188);
            txtAy.Name = "txtAy";
            txtAy.Size = new Size(269, 30);
            txtAy.TabIndex = 6;
            // 
            // FrmOdemeler
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(255, 192, 255);
            ClientSize = new Size(570, 512);
            Controls.Add(dataGridView3);
            Controls.Add(btnOdemeAl);
            Controls.Add(txtOgrSoyad);
            Controls.Add(label5);
            Controls.Add(txtAy);
            Controls.Add(txtKalan);
            Controls.Add(label6);
            Controls.Add(txtOgrAd);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(txtOdenen);
            Controls.Add(label2);
            Controls.Add(txtOgrID);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmOdemeler";
            Text = "Ödemeler";
            Load += FrmOdemeler_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtOgrID;
        private Label label2;
        private TextBox txtOdenen;
        private Label label3;
        private TextBox txtKalan;
        private Button btnOdemeAl;
        private DataGridView dataGridView3;
        private Label label4;
        private TextBox txtOgrAd;
        private Label label5;
        private TextBox txtOgrSoyad;
        private Label label6;
        private TextBox txtAy;
    }
}