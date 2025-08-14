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
    public partial class FrmOdemeler : Form
    {
        public FrmOdemeler()
        {
            InitializeComponent();
        }
        SqlBaglantim bgl = new SqlBaglantim();
        private void FrmOdemeler_Load(object sender, EventArgs e)
        {
            //veritabanına bağlanmak için gerekli olan bağlantı dizisi
            string connectionString = "Data Source=DURU\\SQLEXPRESS;Initial Catalog=YurtKayit;Integrated Security=True;Trust Server Certificate=True";
            //veritabanına atılacak sorgu
            string query = "SELECT * FROM dbo.Borclar"; // Replace with your table name
            // Veritabanına bağlan
            using SqlConnection connection = new(connectionString);
            //veritabanına sorguyu yolla
            SqlDataAdapter dataAdapter = new(query, connection);
            // Boş Veri Tablosu Oluştur
            DataTable dataTable = new();
            // Boş Veri tablosunu veritabanı sorgusundan elde ettiğin veri ile doldur
            dataAdapter.Fill(dataTable);
            // formdaki veritablosuna doldurduğun tabloyu atama yap
            dataGridView3.DataSource = dataTable;

            //this.bolumlerTableAdapter.Fill(this.YurtKayitDataSet.Bolumler);
            ;
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //cliclendiğinde bilgiler gelsin
            int secilen;
            string id, ad,soyad,kalan;
            secilen = dataGridView3.SelectedCells[0].RowIndex;
            id = dataGridView3.Rows[secilen].Cells[0].Value.ToString();
            ad = dataGridView3.Rows[secilen].Cells[1].Value.ToString();
            soyad = dataGridView3.Rows[secilen].Cells[2].Value.ToString();
            kalan = dataGridView3.Rows[secilen].Cells[3].Value.ToString();

            txtOgrAd.Text = ad;
            txtOgrSoyad.Text = soyad;
            txtKalan.Text = kalan;
            txtOgrID.Text = id;
            
        }

        private void btnOdemeAl_Click(object sender, EventArgs e)
        {
            //Ödenen Tutarı Kalan Tutardan Düşme
            int odenen, kalan, yeniborc;
            odenen=Convert.ToInt16(txtOdenen.Text);
            kalan=Convert.ToInt16(txtKalan.Text);
            yeniborc = kalan - odenen;
            txtKalan.Text=yeniborc.ToString();

            //Yeni Tutarı Veri Tabanına Kaydetme
            SqlCommand komut = new SqlCommand("update Borclar set Ogr_kalanborc=@p1 where Ogr_id=@p2", bgl.baglanti());
            komut.Parameters.AddWithValue("@p2", txtOgrID.Text);
            komut.Parameters.AddWithValue("@p1",txtKalan.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Borç Ödendi");

            //Kasa tablosuna eklemek
            SqlCommand komut2 = new SqlCommand("insert into Kasa(OdenenAy,OdenenMiktar) values(@k1,@k2)", bgl.baglanti());
            komut2.Parameters.AddWithValue("@k1", txtAy.Text);
            komut2.Parameters.AddWithValue("@k2", txtOdenen.Text);
            komut2.ExecuteNonQuery();
            bgl.baglanti();

            
        }
    }
}
