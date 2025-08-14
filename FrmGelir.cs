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
    public partial class FrmGelir : Form
    {
        public FrmGelir()
        {
            InitializeComponent();
        }
        SqlBaglantim bgl = new SqlBaglantim();



        private void FrmGelir_Load(object sender, EventArgs e)
        {

            //Kasadaki toplam tutar
            SqlCommand komut = new SqlCommand("SELECT Sum(OdenenMiktar) FROM Kasa", bgl.baglanti());
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                lblPara.Text = oku[0].ToString() + "TL";
            }

            //Tekrarsız olarak ayları listeleme
            SqlCommand komut2 = new SqlCommand("SELECT distinct(OdenenAy) FROM Kasa", bgl.baglanti());
            SqlDataReader oku2 = komut2.ExecuteReader();
            while (oku2.Read())
            {
                cmbAySecin.Items.Add(oku2[0].ToString());
            }




            bgl.baglanti().Close();
        }

        private void cmbAySecin_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("SELECT sum(OdenenMiktar) FROM Kasa WHERE OdenenAy=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", cmbAySecin.Text);
            SqlDataReader oku = komut.ExecuteReader();
            while(oku.Read())
            {
                lblSecilenAy.Text = oku[0].ToString();
            }
            bgl.baglanti().Close();
        }
    }
}
