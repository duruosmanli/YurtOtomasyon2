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
    public partial class FrmGiderler : Form
    {
        public FrmGiderler()
        {
            InitializeComponent();
        }
        SqlBaglantim bgl = new SqlBaglantim();
        private void FrmGiderler_Load(object sender, EventArgs e)
        {
            //veritabanına bağlanmak için gerekli olan bağlantı dizisi
            string connectionString = "Data Source=DURU\\SQLEXPRESS;Initial Catalog=YurtKayit;Integrated Security=True;Trust Server Certificate=True"; // Replace with your actual connection string
            //veritabanına atılacak sorgu
            string query = "SELECT * FROM dbo.Giderler"; // Replace with your table name
            // Veritabanına bağlan
            using SqlConnection connection = new(connectionString);
            //veritabanına sorguyu yolla
            SqlDataAdapter dataAdapter = new(query, connection);
            // Boş Veri Tablosu Oluştur
            DataTable dataTable = new();
            // Boş Veri tablosunu veritabanı sorgusundan elde ettiğin veri ile doldur
            dataAdapter.Fill(dataTable);
            // formdaki veritablosuna doldurduğun tabloyu atama yap
            dataGridView5.DataSource = dataTable;

            //this.bolumlerTableAdapter.Fill(this.YurtKayitDataSet.Bolumler);
            ;
        }
        int secilen2;
        private void dataGridView5_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string elektrik, su, dogal, net, gida, pers, diger;
            secilen2 = dataGridView5.SelectedCells[0].RowIndex;


            elektrik = dataGridView5.Rows[secilen2].Cells[1].Value.ToString();
            su = dataGridView5.Rows[secilen2].Cells[2].Value.ToString();
            dogal = dataGridView5.Rows[secilen2].Cells[3].Value.ToString();
            net = dataGridView5.Rows[secilen2].Cells[4].Value.ToString();
            gida = dataGridView5.Rows[secilen2].Cells[5].Value.ToString();
            pers = dataGridView5.Rows[secilen2].Cells[6].Value.ToString();
            diger = dataGridView5.Rows[secilen2].Cells[7].Value.ToString();


            txtElektrik.Text = elektrik;
            txtSu.Text = su;
            txtDogal.Text = dogal;
            txtNet.Text = net;
            txtGida.Text = gida;
            txtPersonel.Text = pers;
            txtDiger.Text = diger;
        }

        private void btnKaydetGider_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand komut = new SqlCommand("insert into Giderler (Elektrik,Su,Dogalgaz,internet,Gida,Personel,Diger) Values(@p1,@p2,@p3,@p4,@p5,@p6,@p7)", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", txtElektrik.Text);
                komut.Parameters.AddWithValue("@p2", txtSu.Text);
                komut.Parameters.AddWithValue("@p3", txtDogal.Text);
                komut.Parameters.AddWithValue("@p4", txtNet.Text);
                komut.Parameters.AddWithValue("@p5", txtGida.Text);
                komut.Parameters.AddWithValue("@p6", txtPersonel.Text);
                komut.Parameters.AddWithValue("@p7", txtDiger.Text);
                komut.ExecuteNonQuery();

                bgl.baglanti().Close();
                MessageBox.Show("Kayıt Eklendi");
            }
            catch (Exception)
            {

                MessageBox.Show("Hata!");
            }
        }

        private void dataGridView5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnGuncel2_Click(object sender, EventArgs e)
        {
            try
            {

                SqlCommand komut2 = new SqlCommand("UPDATE Giderler SET Elektrik=@p1, Su=@p2, Dogalgaz=@p3, Internet=@p4, Gida=@p5, Personel=@p6, Diger=@p7 WHERE Odeme_id=@p8", bgl.baglanti());

                komut2.Parameters.AddWithValue("@p8", txtGiderId.Text);
                komut2.Parameters.AddWithValue("@p1", txtElektrik.Text);
                komut2.Parameters.AddWithValue("@p2", txtSu.Text);
                komut2.Parameters.AddWithValue("@p3", txtDogal.Text);
                komut2.Parameters.AddWithValue("@p4", txtNet.Text);
                komut2.Parameters.AddWithValue("@p5", txtGida.Text);
                komut2.Parameters.AddWithValue("@p6", txtPersonel.Text);
                komut2.Parameters.AddWithValue("@p7", txtDiger.Text);

                // WHERE şartı için kullanacağınız kriter
                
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

