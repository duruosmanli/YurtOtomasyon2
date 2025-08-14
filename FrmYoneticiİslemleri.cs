using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace YurtOtomasyon2
{
    public partial class FrmYoneticiİslemleri : Form
    {
        public FrmYoneticiİslemleri()
        {
            InitializeComponent();
        }
        SqlBaglantim bgl = new SqlBaglantim();
        private void FrmYoneticiİslemleri_Load(object sender, EventArgs e)
        {
            //veritabanına bağlanmak için gerekli olan bağlantı dizisi
            string connectionString = "Data Source=DURU\\SQLEXPRESS;Initial Catalog=YurtKayit;Integrated Security=True;Trust Server Certificate=True";
            //veritabanına atılacak sorgu
            string query = "SELECT * FROM dbo.Admin"; // Replace with your table name
            // Veritabanına bağlan
            using SqlConnection connection = new(connectionString);
            //veritabanına sorguyu yolla
            SqlDataAdapter dataAdapter = new(query, connection);
            // Boş Veri Tablosu Oluştur
            DataTable dataTable = new();
            // Boş Veri tablosunu veritabanı sorgusundan elde ettiğin veri ile doldur
            dataAdapter.Fill(dataTable);
            // formdaki veritablosuna doldurduğun tabloyu atama yap
            dataGridView6.DataSource = dataTable;

        }

        private void dataGridView6_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnKaydetY_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("insert into Admin(Yonetici_ad,Yonetici_sifre) values(@p1,@p2)", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", txtKullanici.Text);
            komut.Parameters.AddWithValue("@p2", txtSifreYonetici.Text);
            komut.ExecuteNonQuery();
            MessageBox.Show("Yönetici Eklendi");

        }

        private void dataGridView6_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen;
            secilen = dataGridView6.SelectedCells[0].RowIndex;
            string ad, sifre, id;
            id = dataGridView6.Rows[secilen].Cells[0].Value.ToString();
            ad = dataGridView6.Rows[secilen].Cells[1].Value.ToString();
            sifre = dataGridView6.Rows[secilen].Cells[2].Value.ToString();

            txtKullanici.Text = ad;
            txtSifreYonetici.Text = sifre;
            txtYonetici.Text = id;
        }

        private void btnSilY_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand komut = new SqlCommand("delete from Admin where Yonetici_id=@p1", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", txtYonetici.Text);
                komut.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("Silindi");
            }
            catch (Exception)
            {
                MessageBox.Show("Hata");
            }


        }

        private void btnGuncelY_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand komut = new SqlCommand("UPDATE Admin set Yonetici_ad=@p1,Yonetici_sifre=@p2", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", txtKullanici.Text);
                komut.Parameters.AddWithValue("@p2", txtSifreYonetici.Text);
                komut.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("Güncellendi");
            }
            catch (Exception)
            {

                MessageBox.Show("Hata");
            }

        }
    }
}
