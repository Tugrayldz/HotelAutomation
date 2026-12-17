using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
namespace HotelAutomation
{
    public partial class FormGiris : Form
    {
        string baglanti = ConfigurationManager
     .ConnectionStrings["HotelDB"].ConnectionString;


        public FormGiris()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
    string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Kullanıcı adı ve şifre giriniz.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "sp_login_Table_User", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue(
                            "@username", txtKullaniciAdi.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@password", txtSifre.Text);

                        object sonuc = cmd.ExecuteScalar();

                        if (sonuc != null && sonuc != DBNull.Value)
                        {
                            MessageBox.Show("Giriş başarılı!");

                            this.Hide();

                            FormAnaMenu frm = new FormAnaMenu();
                            frm.ShowDialog();

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
                            txtSifre.Clear();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
