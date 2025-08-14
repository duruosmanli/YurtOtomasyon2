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
    public partial class FrmOgrList : Form
    {
        public FrmOgrList()
        {
            InitializeComponent();
        }
        SqlBaglantim sql = new SqlBaglantim();

        private void FrmOgrList_Load(object sender, EventArgs e)
        {
            //veritabanına bağlanmak için gerekli olan bağlantı dizisi
            string connectionString = "Data Source=DURU\\SQLEXPRESS;Initial Catalog=YurtKayit;Integrated Security=True;Trust Server Certificate=True";
            //veritabanına atılacak sorgu
            string query = "SELECT * FROM dbo.Ogrenci"; // Replace with your table name
            // Veritabanına bağlan
            using SqlConnection connection = new(connectionString);
            //veritabanına sorguyu yolla
            SqlDataAdapter dataAdapter = new(query, connection);
            // Boş Veri Tablosu Oluştur
            DataTable dataTable = new();
            // Boş Veri tablosunu veritabanı sorgusundan elde ettiğin veri ile doldur
            dataAdapter.Fill(dataTable);
            // formdaki veritablosuna doldurduğun tabloyu atama yap
            dataGridView4.DataSource = dataTable;

            //this.bolumlerTableAdapter.Fill(this.YurtKayitDataSet.Bolumler);
            ;
        }
        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        int secilen;
        private void dataGridView4_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            secilen=dataGridView4.SelectedCells[0].RowIndex;
            FrmOgrDuzenle fr=new FrmOgrDuzenle();
            fr.id = dataGridView4.Rows[secilen].Cells[0].Value.ToString();
            fr.ad = dataGridView4.Rows[secilen].Cells[1].Value.ToString();
            fr.soyad=dataGridView4.Rows[secilen].Cells[2].Value.ToString();
            fr.Tc = dataGridView4.Rows[secilen ].Cells[3].Value.ToString();
            fr.telefon = dataGridView4.Rows[secilen].Cells[4].Value.ToString();
            fr.dogum=dataGridView4.Rows[secilen].Cells[5].Value.ToString();
            fr.bolum=dataGridView4.Rows[secilen].Cells[6].Value.ToString();
            fr.odano = dataGridView4.Rows[secilen].Cells[7].Value.ToString();
            fr.mail = dataGridView4.Rows[secilen].Cells[8].Value.ToString();           
            fr.veliad = dataGridView4.Rows[secilen].Cells[9].Value.ToString();
            fr.velitel = dataGridView4.Rows[secilen].Cells[10].Value.ToString();
            fr.adres = dataGridView4.Rows[secilen].Cells[11].Value.ToString();
            fr.Show();
        }
    }
}
