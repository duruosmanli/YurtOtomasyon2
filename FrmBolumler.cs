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
using System.Data.SqlClient;


namespace YurtOtomasyon2
{
    public partial class FrmBolumler : Form
    {
        public FrmBolumler()
        {
            InitializeComponent();
        }

        SqlBaglantim bgl=new SqlBaglantim();

        //Form Yüklendiğinde çalışacak metod (form_load)
        private void FrmBolumler_Load(object sender, EventArgs e)
        {
            //veritabanına bağlanmak için gerekli olan bağlantı dizisi
            string connectionString = "Data Source=DURU\\SQLEXPRESS;Initial Catalog=YurtKayit;Integrated Security=True;Trust Server Certificate=True"; // Replace with your actual connection string
            //veritabanına atılacak sorgu
            string query = "SELECT * FROM dbo.Bolumler"; // Replace with your table name
            // Veritabanına bağlan
            using SqlConnection connection = new(connectionString);
            //veritabanına sorguyu yolla
            SqlDataAdapter dataAdapter = new(query, connection);
            // Boş Veri Tablosu Oluştur
            DataTable dataTable = new();
            // Boş Veri tablosunu veritabanı sorgusundan elde ettiğin veri ile doldur
            dataAdapter.Fill(dataTable);
            // formdaki veritablosuna doldurduğun tabloyu atama yap
            dataGridView1.DataSource = dataTable;

            //this.bolumlerTableAdapter.Fill(this.YurtKayitDataSet.Bolumler);
            ;
        }
        int secilen;
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string id, bolumad;
            secilen = dataGridView1.SelectedCells[0].RowIndex;
            id = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            bolumad = dataGridView1.Rows[secilen].Cells[1].Value.ToString();

            txtBolumID.Text = id;
            txtBolumAd.Text = bolumad;
        }

        
        

        private void pcbBolumEkle_Click_1(object sender, EventArgs e)
        {
            try
            {
                
                SqlCommand komut1 = new SqlCommand("insert into Bolumler (Bolum_ad) values (@p1)", bgl.baglanti());
                komut1.Parameters.AddWithValue("@p1", txtBolumAd.Text);
                komut1.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("Bölüm Eklendi");
            }
            catch
            {
                MessageBox.Show("Hata!");
            }
        }

        private void pcbBolumSil_Click(object sender, EventArgs e)
        {
            try
            {
             
                SqlCommand komut2 = new SqlCommand("delete from BOLUMLER where Bolum_id=@p1", bgl.baglanti());
                komut2.Parameters.AddWithValue("@p1", txtBolumID.Text);
                komut2.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("Silme İşlemi Gerçekleşti");

            }
            catch
            {
                MessageBox.Show("Hata!");
            }
        }

        private void pcbBolumDüzenle_Click(object sender, EventArgs e)
        {
            try
            {
                
                SqlCommand komut2 = new SqlCommand("update Bolumler Set Bolum_ad=@p1 where Bolum_id=@p2", bgl.baglanti());
                komut2.Parameters.AddWithValue("@p2", txtBolumID.Text);
                komut2.Parameters.AddWithValue("@p1", txtBolumAd.Text);
                komut2.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("Güncelleme Başarılı");
            }
            catch
            {
                MessageBox.Show("Hata!");
            }
        }
    }
}
