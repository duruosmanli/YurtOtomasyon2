using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design.Behavior;
using Microsoft.Data.SqlClient;

namespace YurtOtomasyon2
{
    public partial class FrmPersonel : Form
    {
        public FrmPersonel()
        {
            InitializeComponent();
        }
        SqlBaglantim bgl = new SqlBaglantim();

        private void dataGridView7_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dataGridView7_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen;
            secilen = dataGridView7.SelectedCells[0].RowIndex;
            string ad, gorev, id;
            id = dataGridView7.Rows[secilen].Cells[0].Value.ToString();
            ad = dataGridView7.Rows[secilen].Cells[1].Value.ToString();
            gorev = dataGridView7.Rows[secilen].Cells[2].Value.ToString();

            txtPersAd.Text = ad;
            txtPersGorev.Text = gorev;
            txtPersID.Text = id;
        }

        private void FrmPersonel_Load(object sender, EventArgs e)
        {
            //veritabanına bağlanmak için gerekli olan bağlantı dizisi
            string connectionString = "Data Source=DURU\\SQLEXPRESS;Initial Catalog=YurtKayit;Integrated Security=True;Trust Server Certificate=True";
            //veritabanına atılacak sorgu
            string query = "SELECT * FROM dbo.Personel"; // Replace with your table name
            // Veritabanına bağlan
            using SqlConnection connection = new(connectionString);
            //veritabanına sorguyu yolla
            SqlDataAdapter dataAdapter = new(query, connection);
            // Boş Veri Tablosu Oluştur
            DataTable dataTable = new();
            // Boş Veri tablosunu veritabanı sorgusundan elde ettiğin veri ile doldur
            dataAdapter.Fill(dataTable);
            // formdaki veritablosuna doldurduğun tabloyu atama yap
            dataGridView7.DataSource = dataTable;
        }

        private void btnKaydetP_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand komut = new SqlCommand("insert into Personel (Personel_adsoyad,Personel_departman) values (@p1,@p2)", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", txtPersAd.Text);
                komut.Parameters.AddWithValue("@p2", txtPersGorev.Text);
                komut.ExecuteNonQuery();
                bgl.baglanti();
                MessageBox.Show("Eklendi");
            }
            catch (Exception)
            {
                MessageBox.Show("Hata");
            }

        }

        private void btnSilP_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand komut = new SqlCommand("DELETE  from Personel WHERE Personel_id=@p1", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", txtPersID.Text);
                komut.ExecuteNonQuery();
                bgl.baglanti();
                MessageBox.Show("Silindi");
            }
            catch (Exception)
            {

                MessageBox.Show("Hata");
            }
        }

        private void btnGuncelP_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand komut = new SqlCommand("UPDATE  Personel Set Personel_adsoyad=@p1,Personel_departman=@p2 WHERE Personel_id=@p3", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", txtPersAd.Text);
                komut.Parameters.AddWithValue("@p2", txtPersGorev.Text);
                komut.Parameters.AddWithValue("@p3", txtPersID.Text);
                komut.ExecuteNonQuery();
                bgl.baglanti();
                MessageBox.Show("Güncellendi");
            }
            
            catch (Exception)
            {

                MessageBox.Show("Hata");
            }
        }
    }
}
