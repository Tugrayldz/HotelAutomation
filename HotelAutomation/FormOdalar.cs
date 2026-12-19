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
    public partial class FormOdalar : Form
    {
        string baglanti = ConfigurationManager
    .ConnectionStrings["HotelDB"].ConnectionString;
        int secilenOdaId = 0;

        public FormOdalar()
        {
            InitializeComponent();
        }

        private void FormOdalar_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT type_id, type_name FROM Table_RoomType", con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbOdaTipi.DisplayMember = "type_name";
                        cmbOdaTipi.ValueMember = "type_id";
                        cmbOdaTipi.DataSource = dt;
                    }
                }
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

        private void btnListele_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "sp_new_select_Table_Room", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();

                        da.Fill(dt);
                        dgvOdalar.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOdaNo.Text) ||
    cmbOdaTipi.SelectedValue == null)
            {
                MessageBox.Show("Oda numarası ve oda tipi giriniz.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "sp_new_insert_Table_Room", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue(
                            "@room_number", txtOdaNo.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@type_id", cmbOdaTipi.SelectedValue);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Oda başarıyla eklendi.");

                btnListele.PerformClick();
                txtOdaNo.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvOdalar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek odayı seçiniz.");
                return;
            }

            int odaId = Convert.ToInt32(
                dgvOdalar.SelectedRows[0].Cells["room_id"].Value);

            DialogResult sonuc = MessageBox.Show(
                "Seçilen oda silinsin mi?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sonuc != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "sp_new_delete_Table_Room", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@room_id", odaId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Oda başarıyla silindi.");
                btnListele.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnGuncelleBaslat_Click(object sender, EventArgs e)
        {
            if (dgvOdalar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek odayı seçiniz.");
                return;
            }

            DataGridViewRow satir = dgvOdalar.SelectedRows[0];

            secilenOdaId = Convert.ToInt32(
                satir.Cells["room_id"].Value);

            txtOdaNo.Text = satir.Cells["room_number"].Value.ToString();

            cmbOdaTipi.SelectedIndex = cmbOdaTipi.FindStringExact(
                satir.Cells["type_name"].Value.ToString());
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenOdaId == 0)
            {
                MessageBox.Show("Önce Güncelleme Başlat butonuna basınız.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtOdaNo.Text) ||
                cmbOdaTipi.SelectedValue == null)
            {
                MessageBox.Show("Oda bilgilerini eksiksiz giriniz.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "sp_new_update_Table_Room", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue(
                            "@room_id", secilenOdaId);

                        cmd.Parameters.AddWithValue(
                            "@room_number", txtOdaNo.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@type_id", cmbOdaTipi.SelectedValue);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Oda başarıyla güncellendi.");

                secilenOdaId = 0;
                txtOdaNo.Clear();
                btnListele.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lblArama_Click(object sender, EventArgs e)
        {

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
                        "sp_new_search_Table_Room", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@arama", SqlDbType.NVarChar, 100)
                            .Value = txtArama.Text.Trim();

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();

                        da.Fill(dt);
                        dgvOdalar.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama hatası: " + ex.Message);
            }
        }

        private void dgvOdalar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvOdalar.Columns["room_id"].HeaderText = "ID";
            dgvOdalar.Columns["room_number"].HeaderText = "Oda No";
            dgvOdalar.Columns["type_name"].HeaderText = "Oda Tipi";
            dgvOdalar.Columns["capacity"].HeaderText = "Kapasite";
            dgvOdalar.Columns["daily_price"].HeaderText = "Günlük Ücret";

            dgvOdalar.Columns["room_id"].FillWeight = 35;
            dgvOdalar.Columns["daily_price"].FillWeight = 130;

            dgvOdalar.Columns["daily_price"].DefaultCellStyle.Format = "#,##0.00 'TL'";
        }
    }
}
