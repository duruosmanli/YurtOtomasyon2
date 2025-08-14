
using Microsoft.Data.SqlClient;


namespace YurtOtomasyon2
{
    public partial class FrmOgrKayit : Form
    {
        public FrmOgrKayit()
        {
            InitializeComponent();
        }
        SqlBaglantim bgl = new SqlBaglantim();



        private void mskOgrTel_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }


        private void FrmOgrKayit_Load(object sender, EventArgs e)

        {   //BÖLÜMLERÝ LÝSTELEME KOMUTLARI

            SqlCommand komut = new SqlCommand("Select Bolum_ad From Bolumler", bgl.baglanti());
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                if (oku[0] != DBNull.Value)
                {
                    cmbBolum.Items.Add(oku[0].ToString());
                }
            }
            bgl.baglanti().Close();

            //BOÞ ODALARI LÝSTELEME KOMUTLARI

            SqlCommand komut2 = new SqlCommand("SELECT Oda_no FROM Odalar WHERE Oda_kapasite!=Oda_aktif", bgl.baglanti());
            SqlDataReader oku2 = komut2.ExecuteReader();
            while (oku2.Read())
                if (oku2[0] != DBNull.Value)
                {
                    cmbOdaNo.Items.Add(oku2[0].ToString());
                }
            bgl.baglanti().Close();

        }


        private void txtOgrMail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtOgrAd_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {

                SqlCommand komutKaydet = new SqlCommand("insert into Ogrenci(Ogr_ad,Ogr_soyad,Ogr_tc,Ogr_tel,Ogr_dogum,Ogr_bolum,Ogr_oda,Ogr_mail,Ogr_veliAdSoyad,Ogr_veliTel,Ogr_veliAdres) values(@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11)", bgl.baglanti());
                komutKaydet.Parameters.AddWithValue("@p1", txtOgrAd.Text);
                komutKaydet.Parameters.AddWithValue("@p2", txtOgrSoyad.Text);
                komutKaydet.Parameters.AddWithValue("@p3", mskTc.Text);
                komutKaydet.Parameters.AddWithValue("@p4", mskOgrTel.Text);
                komutKaydet.Parameters.AddWithValue("@p5", mskDogum.Text);
                komutKaydet.Parameters.AddWithValue("@p6", cmbBolum.Text);
                komutKaydet.Parameters.AddWithValue("@p7", cmbOdaNo.Text);
                komutKaydet.Parameters.AddWithValue("@p8", txtOgrMail.Text);
                komutKaydet.Parameters.AddWithValue("@p9", txtVeliAdSoyad.Text);
                komutKaydet.Parameters.AddWithValue("@p10", mskVeliTel.Text);
                komutKaydet.Parameters.AddWithValue("@p11", rchAdres.Text);
                komutKaydet.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("Kayýt Olundu");

                //Öðrenci id'yi Labela çekmek
                SqlCommand komut = new SqlCommand("select Ogr_id from Ogrenci", bgl.baglanti());
                SqlDataReader oku = komut.ExecuteReader();
                while (oku.Read())
                {
                    label11.Text = oku[0].ToString();
                }
                bgl.baglanti().Close();

                //Öðrenci Borç Alaný Oluþturma
                SqlCommand komutKaydet2 = new SqlCommand("insert into Borclar(Ogr_id,Ogr_ad,Ogr_soyad) values(@b1,@b2,@b3)", bgl.baglanti());
                komutKaydet2.Parameters.AddWithValue("@b1", label11.Text);
                komutKaydet2.Parameters.AddWithValue("@b2", txtOgrAd.Text);
                komutKaydet2.Parameters.AddWithValue("@b3", txtOgrSoyad.Text);
                komutKaydet2.ExecuteNonQuery();
                bgl.baglanti().Close();

                //Öðrenci Oda Kontenjaný Arttýrma
                SqlCommand komutoda = new SqlCommand("UPDATE Odalar SET Oda_aktif=Oda_aktif+1 WHERE Oda_no=@oda1", bgl.baglanti());
                komutoda.Parameters.AddWithValue("@oda1",cmbOdaNo.Text);
                komutoda.ExecuteNonQuery();
                bgl.baglanti().Close();

            }
            catch (Exception)
            {

                MessageBox.Show("HATA!");
            }

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
