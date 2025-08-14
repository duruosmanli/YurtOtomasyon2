namespace YurtOtomasyon2
{
    partial class FrmGelir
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGelir));
            label1 = new Label();
            lblPara = new Label();
            cmbAySecin = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            lblSecilenAy = new Label();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(261, 39);
            label1.Name = "label1";
            label1.Size = new Size(129, 21);
            label1.TabIndex = 0;
            label1.Text = "Kasadaki Para:";
            // 
            // lblPara
            // 
            lblPara.AutoSize = true;
            lblPara.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblPara.ForeColor = Color.Black;
            lblPara.Location = new Point(396, 39);
            lblPara.Name = "lblPara";
            lblPara.Size = new Size(21, 21);
            lblPara.TabIndex = 0;
            lblPara.Text = "0";
            // 
            // cmbAySecin
            // 
            cmbAySecin.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbAySecin.FormattingEnabled = true;
            cmbAySecin.Location = new Point(32, 81);
            cmbAySecin.Name = "cmbAySecin";
            cmbAySecin.Size = new Size(199, 29);
            cmbAySecin.TabIndex = 1;
            cmbAySecin.SelectedIndexChanged += cmbAySecin_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(32, 57);
            label2.Name = "label2";
            label2.Size = new Size(84, 21);
            label2.TabIndex = 0;
            label2.Text = "Ay Seçin:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(261, 86);
            label3.Name = "label3";
            label3.Size = new Size(98, 21);
            label3.TabIndex = 0;
            label3.Text = "Seçilen Ay:";
            // 
            // lblSecilenAy
            // 
            lblSecilenAy.AutoSize = true;
            lblSecilenAy.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblSecilenAy.ForeColor = Color.Black;
            lblSecilenAy.Location = new Point(396, 86);
            lblSecilenAy.Name = "lblSecilenAy";
            lblSecilenAy.Size = new Size(21, 21);
            lblSecilenAy.TabIndex = 0;
            lblSecilenAy.Text = "0";
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // FrmGelir
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(502, 168);
            Controls.Add(cmbAySecin);
            Controls.Add(lblSecilenAy);
            Controls.Add(lblPara);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label1);
            ForeColor = Color.FromArgb(255, 192, 255);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmGelir";
            Text = "Gelir İstatistik";
            Load += FrmGelir_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblPara;
        private ComboBox cmbAySecin;
        private Label label2;
        private Label label3;
        private Label lblSecilenAy;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
    }
}