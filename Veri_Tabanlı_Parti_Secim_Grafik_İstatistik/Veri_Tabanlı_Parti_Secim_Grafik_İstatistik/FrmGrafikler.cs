using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Veri_Tabanlı_Parti_Secim_Grafik_İstatistik
{

    public partial class FrmGrafikler : Form
    {
        public FrmGrafikler()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(
        @"Data Source=localhost;Initial Catalog=DBSECIMPROJE;Integrated Security=True;TrustServerCertificate=True");

        void GrafikGetir()
        {
            chart1.Series["Partiler"].Points.Clear();

            baglanti.Open();
            SqlCommand komut = new SqlCommand(
            "Select SUM(APARTI),SUM(BPARTI),SUM(CPARTI),SUM(DPARTI),SUM(EPARTI) FROM TBLILCE", baglanti);

            SqlDataReader dr = komut.ExecuteReader();

            while (dr.Read())
            {
                chart1.Series["Partiler"].Points.AddXY("A PARTİ", dr[0]);
                chart1.Series["Partiler"].Points.AddXY("B PARTİ", dr[1]);
                chart1.Series["Partiler"].Points.AddXY("C PARTİ", dr[2]);
                chart1.Series["Partiler"].Points.AddXY("D PARTİ", dr[3]);
                chart1.Series["Partiler"].Points.AddXY("E PARTİ", dr[4]);
            }

            dr.Close();
            baglanti.Close();
        }
        public void YenileGrafik()
        {
            chart1.Series["Partiler"].Points.Clear();
            GrafikGetir();
        }
        private void FrmGrafikler_Load(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand("Select ILCEAD from TBLILCE", baglanti);
            SqlDataReader dr = komut.ExecuteReader();

            while (dr.Read())
            {
                comboBox1.Items.Add(dr[0]);
            }

            dr.Close();
            baglanti.Close();

            GrafikGetir();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
            "Select * From TBLILCE where ILCEAD=@P1", baglanti);

            komut.Parameters.AddWithValue("@P1", comboBox1.Text);

            SqlDataReader dr = komut.ExecuteReader();

            while (dr.Read())
            {
                progressBar1.Value = int.Parse(dr[2].ToString());
                progressBar2.Value = int.Parse(dr[3].ToString());
                progressBar3.Value = int.Parse(dr[4].ToString());
                progressBar4.Value = int.Parse(dr[5].ToString());
                progressBar5.Value = int.Parse(dr[6].ToString());

                LblA.Text = dr[2].ToString();
                LblB.Text = dr[3].ToString();
                LblC.Text = dr[4].ToString();
                LblD.Text = dr[5].ToString();
                LblE.Text = dr[6].ToString();
            }

            dr.Close();
            baglanti.Close();
            GrafikGetir();
        }
        private void progressBar2_Click(object sender, EventArgs e)
        {

        }
    }


}