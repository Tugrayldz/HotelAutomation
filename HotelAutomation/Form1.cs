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
    public partial class Form1 : Form
    {
        int secilenMusteriId = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBaglantitest_Click(object sender, EventArgs e)
        {
            string connectionString =
        ConfigurationManager.ConnectionStrings["HotelDB"].ConnectionString;

            try
            {
                using (SqlConnection connection =
                       new SqlConnection(connectionString))
                {
                    connection.Open();
                    MessageBox.Show("SQL bağlantısı başarılı!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtTelefon_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMail_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
    string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve soyad boş bırakılamaz!");
                return;
            }
            if (!string.IsNullOrWhiteSpace(txtTelefon.Text) &&
    !System.Text.RegularExpressions.Regex.IsMatch(
        txtTelefon.Text.Trim(), @"^[0-9]{10,11}$"))
            {
                MessageBox.Show("Telefon numarası 10 veya 11 rakam olmalıdır!");
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtMail.Text) &&
                !System.Text.RegularExpressions.Regex.IsMatch(
                    txtMail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Geçerli bir e-posta adresi giriniz!");
                return;
            }
            try
            {
                string connectionString =
                    ConfigurationManager.ConnectionStrings["HotelDB"].ConnectionString;

                using (SqlConnection connection =
                       new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command =
                           new SqlCommand("sp_new_insert_Table_Customer", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@customer_name", txtAd.Text);
                        command.Parameters.AddWithValue("@customer_surname", txtSoyad.Text);
                        command.Parameters.AddWithValue("@customer_tel", txtTelefon.Text);
                        command.Parameters.AddWithValue("@customer_mail", txtMail.Text);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Müşteri başarıyla eklendi!");

                btnListele.PerformClick();

                txtAd.Clear();
                txtSoyad.Clear();
                txtTelefon.Clear();
                txtMail.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString =
                    ConfigurationManager.ConnectionStrings["HotelDB"].ConnectionString;

                using (SqlConnection connection =
                       new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command =
                           new SqlCommand("sp_new_select_Table_Customer", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        SqlDataAdapter adapter = new SqlDataAdapter(command);

                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dgvMusteriler.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvMusteriler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir müşteri seçiniz!");
                return;
            }

            int customer_id = Convert.ToInt32(
                dgvMusteriler.SelectedRows[0].Cells["customer_id"].Value);

            DialogResult sonuc = MessageBox.Show(
                "Müşteriyi silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (sonuc != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string connectionString =
                    ConfigurationManager.ConnectionStrings["HotelDB"].ConnectionString;

                using (SqlConnection connection =
                       new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command =
                           new SqlCommand("sp_new_delete_Table_Customer", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@customer_id", customer_id);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Müşteri başarıyla silindi!");

                btnListele.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnGuncelleBaslat_Click(object sender, EventArgs e)
        {
            if (dgvMusteriler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir müşteri seçiniz!");
                return;
            }

            DataGridViewRow satir = dgvMusteriler.SelectedRows[0];

            secilenMusteriId = Convert.ToInt32(
                satir.Cells["customer_id"].Value);

            txtAd.Text = satir.Cells["customer_name"].Value.ToString();

            txtSoyad.Text = satir.Cells["customer_surname"].Value.ToString();

            txtTelefon.Text = satir.Cells["customer_tel"].Value.ToString();

            txtMail.Text = satir.Cells["customer_mail"].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenMusteriId == 0)
            {
                MessageBox.Show("Önce güncelleme başlatınız!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve soyad boş bırakılamaz!");
                return;
            }
            if (!string.IsNullOrWhiteSpace(txtTelefon.Text) &&
    !System.Text.RegularExpressions.Regex.IsMatch(
        txtTelefon.Text.Trim(), @"^[0-9]{10,11}$"))
            {
                MessageBox.Show("Telefon numarası 10 veya 11 rakam olmalıdır!");
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtMail.Text) &&
                !System.Text.RegularExpressions.Regex.IsMatch(
                    txtMail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Geçerli bir e-posta adresi giriniz!");
                return;
            }
            try
            {
                string connectionString =
                    ConfigurationManager.ConnectionStrings["HotelDB"].ConnectionString;

                using (SqlConnection connection =
                       new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command =
                           new SqlCommand("sp_new_update_Table_Customer", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@customer_id", secilenMusteriId);
                        command.Parameters.AddWithValue("@customer_name", txtAd.Text);
                        command.Parameters.AddWithValue("@customer_surname", txtSoyad.Text);
                        command.Parameters.AddWithValue("@customer_tel", txtTelefon.Text);
                        command.Parameters.AddWithValue("@customer_mail", txtMail.Text);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Müşteri başarıyla güncellendi!");

                secilenMusteriId = 0;

                txtAd.Clear();
                txtSoyad.Clear();
                txtTelefon.Clear();
                txtMail.Clear();

                btnListele.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnOdalar_Click(object sender, EventArgs e)
        {
            FormOdalar frm = new FormOdalar();
            frm.ShowDialog();
        }

        private void btnRezervasyonlar_Click(object sender, EventArgs e)
        {
            FormRezervasyon frm = new FormRezervasyon();
            frm.ShowDialog();
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            
       
            try
            {
                using (SqlConnection conn = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["HotelDB"].ConnectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "sp_new_search_Table_Customer", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@arama", SqlDbType.NVarChar, 100)
                            .Value = txtArama.Text.Trim();

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();

                        da.Fill(dt);
                        dgvMusteriler.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama hatası: " + ex.Message);
            }
        }

        private void txtSoyad_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvMusteriler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvMusteriler_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvMusteriler.Columns["customer_id"].HeaderText = "ID";
            dgvMusteriler.Columns["customer_name"].HeaderText = "Ad";
            dgvMusteriler.Columns["customer_surname"].HeaderText = "Soyad";
            dgvMusteriler.Columns["customer_tel"].HeaderText = "Telefon";
            dgvMusteriler.Columns["customer_mail"].HeaderText = "E-posta";

            dgvMusteriler.Columns["customer_id"].FillWeight = 35;
            dgvMusteriler.Columns["customer_mail"].FillWeight = 150;
        }
    }
    }

