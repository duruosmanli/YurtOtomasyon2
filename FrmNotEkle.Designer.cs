namespace YurtOtomasyon2
{
    partial class FrmNotEkle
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
            btnKaydet = new Button();
            rchNot = new RichTextBox();
            saveFileDialog1 = new SaveFileDialog();
            SuspendLayout();
            // 
            // btnKaydet
            // 
            btnKaydet.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydet.Location = new Point(276, 364);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(185, 49);
            btnKaydet.TabIndex = 0;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // rchNot
            // 
            rchNot.BackColor = SystemColors.ButtonFace;
            rchNot.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            rchNot.Location = new Point(8, 9);
            rchNot.Name = "rchNot";
            rchNot.Size = new Size(728, 339);
            rchNot.TabIndex = 1;
            rchNot.Text = "";
            // 
            // FrmNotEkle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSeaGreen;
            ClientSize = new Size(742, 438);
            Controls.Add(rchNot);
            Controls.Add(btnKaydet);
            Name = "FrmNotEkle";
            Text = "FrmNotEkle";
            Load += FrmNotEkle_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnKaydet;
        private RichTextBox rchNot;
        private SaveFileDialog saveFileDialog1;
    }
}