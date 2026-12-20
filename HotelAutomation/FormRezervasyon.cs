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
    public partial class FormRezervasyon : Form
    {
        string baglanti = ConfigurationManager
    .ConnectionStrings["HotelDB"].ConnectionString;

        int secilenRezervasyonId = 0;

        public FormRezervasyon()
        {
            InitializeComponent();

            cmbDurum.Items.Clear();
            cmbDurum.Items.Add("Aktif");
            cmbDurum.Items.Add("İptal Edildi");
            cmbDurum.Items.Add("Tamamlandı");
            cmbDurum.SelectedIndex = 0;
            cmbDurum.Enabled = true;
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;

            dtpGiris.Value = DateTime.Today;
            dtpCikis.Value = DateTime.Today.AddDays(1);
        }

        private void lblDurum_Click(object sender, EventArgs e)
        {

        }

        private void FormRezervasyon_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "sp_new_select_Table_Customer", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dt.Columns.Add("full_name", typeof(string),
                            "customer_name + ' ' + customer_surname");

                        cmbMusteri.DisplayMember = "full_name";
                        cmbMusteri.ValueMember = "customer_id";
                        cmbMusteri.DataSource = dt;
                    }
                    using (SqlCommand cmd = new SqlCommand(
    "sp_new_select_Table_Room", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbOda.DisplayMember = "room_number";
                        cmbOda.ValueMember = "room_id";
                        cmbOda.DataSource = dt;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (cmbOda.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir oda seçiniz.");
                return;
            }

            int gunSayisi = (dtpCikis.Value.Date -
                             dtpGiris.Value.Date).Days;

            if (gunSayisi <= 0)
            {
                MessageBox.Show("Çıkış tarihi giriş tarihinden sonra olmalıdır.");
                return;
            }

            DataRowView secilenOda = (DataRowView)cmbOda.SelectedItem;

            decimal gunlukFiyat = Convert.ToDecimal(
                secilenOda["daily_price"]);

            decimal toplamUcret = gunSayisi * gunlukFiyat;

            txtToplamUcret.Text = toplamUcret.ToString("F2");
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "sp_new_select_Table_Reservation", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvRezervasyonlar.DataSource = dt;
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
            if (cmbDurum.Text != "Aktif")
            {
                MessageBox.Show("Yeni rezervasyonun durumu Aktif olmalıdır!");
                return;
            }
            if (cmbMusteri.SelectedValue == null ||
    cmbOda.SelectedValue == null)
            {
                MessageBox.Show("Müşteri ve oda seçiniz.");
                return;
            }

            if (dtpCikis.Value.Date <= dtpGiris.Value.Date)
            {
                MessageBox.Show("Çıkış tarihi hatalı!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "sp_new_insert_Table_Reservation", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue(
                            "@customer_id", cmbMusteri.SelectedValue);

                        cmd.Parameters.AddWithValue(
                            "@room_id", cmbOda.SelectedValue);

                        cmd.Parameters.Add("@check_in", SqlDbType.Date)
                            .Value = dtpGiris.Value.Date;

                        cmd.Parameters.Add("@check_out", SqlDbType.Date)
                            .Value = dtpCikis.Value.Date;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Rezervasyon başarıyla eklendi.");
                btnListele.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvRezervasyonlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen rezervasyon seçiniz.");
                return;
            }

            int id = Convert.ToInt32(
                dgvRezervasyonlar.SelectedRows[0]
                .Cells["reservation_id"].Value);

            DialogResult sonuc = MessageBox.Show(
                "Rezervasyon silinsin mi?",
                "Silme Onayı",
                MessageBoxButtons.YesNo);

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
                        "sp_new_delete_Table_Reservation", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@reservation_id", id);

                        cmd.ExecuteNonQuery();
                    }
                }

                secilenRezervasyonId = 0;

                MessageBox.Show("Rezervasyon silindi.");
                btnListele.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenRezervasyonId == 0)
            {
                MessageBox.Show("Önce Güncelleme Başlat butonuna basınız.");
                return;
            }

            if (cmbMusteri.SelectedValue == null ||
                cmbOda.SelectedValue == null)
            {
                MessageBox.Show("Müşteri ve oda seçiniz.");
                return;
            }

            if (dtpCikis.Value.Date <= dtpGiris.Value.Date)
            {
                MessageBox.Show("Çıkış tarihi hatalı!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "sp_new_update_Table_Reservation", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue(
                            "@reservation_id", secilenRezervasyonId);

                        cmd.Parameters.AddWithValue(
                            "@customer_id", cmbMusteri.SelectedValue);

                        cmd.Parameters.AddWithValue(
                            "@room_id", cmbOda.SelectedValue);

                        cmd.Parameters.Add("@check_in", SqlDbType.Date)
                            .Value = dtpGiris.Value.Date;

                        cmd.Parameters.Add("@check_out", SqlDbType.Date)
                            .Value = dtpCikis.Value.Date;
                        string durum = "Active";

                        if (cmbDurum.Text == "İptal Edildi")
                        {
                            durum = "Cancelled";
                        }
                        else if (cmbDurum.Text == "Tamamlandı")
                        {
                            durum = "Completed";
                        }

                        cmd.Parameters.AddWithValue("@status", durum);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Rezervasyon güncellendi.");

                secilenRezervasyonId = 0;
                txtToplamUcret.Clear();

                btnListele.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnGuncelleBaslat_Click(object sender, EventArgs e)
        {
            if (dgvRezervasyonlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen rezervasyon seçiniz.");
                return;
            }

            DataGridViewRow satir =
                dgvRezervasyonlar.SelectedRows[0];

            secilenRezervasyonId = Convert.ToInt32(
                satir.Cells["reservation_id"].Value);

            cmbMusteri.SelectedValue = Convert.ToInt32(
                satir.Cells["customer_id"].Value);

            cmbOda.SelectedValue = Convert.ToInt32(
                satir.Cells["room_id"].Value);

            dtpGiris.Value = Convert.ToDateTime(
                satir.Cells["check_in"].Value);

            dtpCikis.Value = Convert.ToDateTime(
                satir.Cells["check_out"].Value);

            txtToplamUcret.Text = Convert.ToDecimal(
                satir.Cells["total_price"].Value).ToString("F2");
            string durum = satir.Cells["status"].Value.ToString();

            if (durum == "Active")
            {
                cmbDurum.SelectedItem = "Aktif";
            }
            else if (durum == "Cancelled")
            {
                cmbDurum.SelectedItem = "İptal Edildi";
            }
            else if (durum == "Completed")
            {
                cmbDurum.SelectedItem = "Tamamlandı";
            }
            MessageBox.Show("Güncelleme başlatıldı.");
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
                        "sp_new_search_Table_Reservation", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@arama", SqlDbType.NVarChar, 100)
                            .Value = txtArama.Text.Trim();

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();

                        da.Fill(dt);
                        dgvRezervasyonlar.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama hatası: " + ex.Message);
            }
        }

        private void dgvRezervasyonlar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvRezervasyonlar.Columns["reservation_id"].HeaderText = "ID";
            dgvRezervasyonlar.Columns["customer_name"].HeaderText = "Ad";
            dgvRezervasyonlar.Columns["customer_surname"].HeaderText = "Soyad";
            dgvRezervasyonlar.Columns["room_number"].HeaderText = "Oda No";
            dgvRezervasyonlar.Columns["check_in"].HeaderText = "Giriş";
            dgvRezervasyonlar.Columns["check_out"].HeaderText = "Çıkış";
            dgvRezervasyonlar.Columns["total_price"].HeaderText = "Ücret";
            dgvRezervasyonlar.Columns["status"].HeaderText = "Durum";

            dgvRezervasyonlar.Columns["customer_id"].Visible = false;
            dgvRezervasyonlar.Columns["room_id"].Visible = false;

            dgvRezervasyonlar.Columns["reservation_id"].FillWeight = 40;
            dgvRezervasyonlar.Columns["room_number"].FillWeight = 85;
            
            dgvRezervasyonlar.Columns["status"].FillWeight = 75;

            dgvRezervasyonlar.Columns["check_in"].DefaultCellStyle.Format = "dd.MM.yyyy";
            dgvRezervasyonlar.Columns["check_out"].DefaultCellStyle.Format = "dd.MM.yyyy";
            dgvRezervasyonlar.Columns["total_price"].DefaultCellStyle.Format = "#,##0.00 'TL'";
        }

        private void dgvRezervasyonlar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
    dgvRezervasyonlar.Columns[e.ColumnIndex].Name == "status"
    && e.Value != null)
            {
                switch (e.Value.ToString())
                {
                    case "Active":
                        e.Value = "Aktif";
                        break;

                    case "Cancelled":
                        e.Value = "İptal Edildi";
                        break;

                    case "Completed":
                        e.Value = "Tamamlandı";
                        break;
                }

                e.FormattingApplied = true;
            }
        }

        private void btnMusaitOdalar_Click(object sender, EventArgs e)
        {
            if (dtpCikis.Value.Date <= dtpGiris.Value.Date)
            {
                MessageBox.Show("Çıkış tarihi hatalı!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "sp_new_available_Table_Room", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@check_in", SqlDbType.Date)
                            .Value = dtpGiris.Value.Date;

                        cmd.Parameters.Add("@check_out", SqlDbType.Date)
                            .Value = dtpCikis.Value.Date;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        string sonuc = "";

                        foreach (DataRow satir in dt.Rows)
                        {
                            sonuc += satir["room_number"].ToString()
                                + " - " + satir["type_name"].ToString()
                                + "\n";
                        }

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Müsait oda bulunamadı.");
                        }
                        else
                        {
                            MessageBox.Show(sonuc,
                                "Müsait Odalar");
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
