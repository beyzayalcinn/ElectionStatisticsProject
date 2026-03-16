using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Veri_Tabanlı_Parti_Secim_Grafik_İstatistik
{
    public partial class FrmOyGiris : Form
    {
        public FrmOyGiris()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(
        @"Data Source=localhost;Initial Catalog=DBSECIMPROJE;Integrated Security=True;TrustServerCertificate=True");

        private void BtnOyGiris_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand(
                "INSERT INTO TBLILCE (ILCEAD, APARTI, BPARTI, CPARTI, DPARTI, EPARTI) " +
                "VALUES (@P1,@P2,@P3,@P4,@P5,@P6)", baglanti);

            komut.Parameters.AddWithValue("@P1", TxtİlceAd.Text);
            komut.Parameters.AddWithValue("@P2", int.Parse(TxtA.Text));
            komut.Parameters.AddWithValue("@P3", int.Parse(TxtB.Text));
            komut.Parameters.AddWithValue("@P4", int.Parse(TxtC.Text));
            komut.Parameters.AddWithValue("@P5", int.Parse(TxtD.Text));
            komut.Parameters.AddWithValue("@P6", int.Parse(TxtE.Text));

            komut.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Oy Girişi Gerçekleşti");

           
            foreach (Form frm in Application.OpenForms)
            {
                if (frm is FrmGrafikler grafikForm)
                {
                    grafikForm.YenileGrafik();
                }
            }
        }

        private void BtnGrafikler_Click(object sender, EventArgs e)
        {
            FrmGrafikler fr = new FrmGrafikler();
            fr.Show();
        }

    }
}