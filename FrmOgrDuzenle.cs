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
    public partial class FrmOgrDuzenle : Form
    {
        public FrmOgrDuzenle()
        {
            InitializeComponent();
        }
        SqlBaglantim bgl = new SqlBaglantim();

        public string id, ad, soyad, Tc, telefon, bolum, dogum, odano, mail, veliad, velitel, adres;
        private void FrmOgrDuzenle_Load(object sender, EventArgs e)
        {
            txtOgrID.Text = id;
            txtOgrAd.Text = ad;
            txtOgrSoyad.Text = soyad;
            mskTc.Text = Tc;
            mskOgrTel.Text = telefon;
            mskDogum.Text = dogum;
            cmbBolum.Text = bolum;
            cmbOdaNo.Text = odano;
            txtOgrMail.Text = mail;
            txtVeliAdSoyad.Text = veliad;
            mskVeliTel.Text = velitel;
            rchAdres.Text = adres;

        }
        //BOŞ ODALARI LİSTELEME KOMUTLARI

       




    private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand komut = new SqlCommand("UPDATE Ogrenci set Ogr_ad=@p2,Ogr_soyad=@p3,Ogr_tc=@p4,Ogr_tel=@p5,Ogr_dogum=@p6,Ogr_bolum=@p7,Ogr_oda=@p8,Ogr_mail=@p9,Ogr_veliAdSoyad=@p10,Ogr_veliTel=@p11,Ogr_veliAdres=@p12 WHERE Ogr_id=@p1", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", txtOgrID.Text);
                komut.Parameters.AddWithValue("@p2", txtOgrAd.Text);
                komut.Parameters.AddWithValue("@p3", txtOgrSoyad.Text);
                komut.Parameters.AddWithValue("@p4", mskTc.Text);
                komut.Parameters.AddWithValue("@p5", mskOgrTel.Text);
                komut.Parameters.AddWithValue("@p6", mskDogum.Text);
                komut.Parameters.AddWithValue("@p7", cmbBolum.Text);
                komut.Parameters.AddWithValue("@p8", cmbOdaNo.Text);
                komut.Parameters.AddWithValue("@p9", txtOgrMail.Text);
                komut.Parameters.AddWithValue("@p10", txtVeliAdSoyad.Text);
                komut.Parameters.AddWithValue("@p11", mskVeliTel.Text);
                komut.Parameters.AddWithValue("@p12", rchAdres.Text);
                komut.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("Güncellendi");
            }
            catch (Exception)
            {
                MessageBox.Show("Hata");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Öğrenci Sildim

            SqlCommand komutsil = new SqlCommand("DELETE FROM Ogrenci WHERE Ogr_id=@k1", bgl.baglanti());
            komutsil.Parameters.AddWithValue("@k1", txtOgrID.Text);
            komutsil.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Silindi");





            //Oda kontenjanı Azaltma
            SqlCommand komutoda = new SqlCommand("UPDATE Odalar set Oda_aktif=Oda_aktif-1 WHERE Oda_no=@y1", bgl.baglanti());
            komutoda.Parameters.AddWithValue("@y1", cmbOdaNo.Text);
            komutoda.ExecuteNonQuery();
            bgl.baglanti().Close();

        }
    }
}
