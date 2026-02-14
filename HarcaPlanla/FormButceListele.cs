using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;

namespace HarcaPlanla
{
    public partial class FormButceListele : Form
    {
        public FormButceListele()
        {
            InitializeComponent();
        }

        VeriTi VeriTi = new VeriTi();

        public void listele()
        {
            try
            {
                using (SQLiteConnection baglanti = VeriTi.Baglan())
                {
                    baglanti.Open();

                    int kullaniciId = 0;

                    // Kullanıcı ID çek
                    string kullaniciQuery = "SELECT ID FROM Kullanicilar WHERE KullaniciAdi = @ad";
                    using (SQLiteCommand cmdKullanici = new SQLiteCommand(kullaniciQuery, baglanti))
                    {
                        cmdKullanici.Parameters.AddWithValue("@ad", ClassKullanici.KullaniciAdi);
                        var sonuc = cmdKullanici.ExecuteScalar();

                        if (sonuc == null)
                        {
                            MessageBox.Show("Kullanıcı bulunamadı.");
                            return;
                        }

                        kullaniciId = Convert.ToInt32(sonuc);
                    }

                    // Bütçeleri listele
                    string query = @"SELECT b.ID, o.YontemAdi, b.ButceMiktari 
                                     FROM Butceler b 
                                     JOIN OdemeYontemleri o 
                                     ON b.OdemeYontemiID = o.ID 
                                     WHERE b.KullaniciID = @kullaniciID";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@kullaniciID", kullaniciId);

                        SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dataGridView1.DataSource = dt;

                        if (dt.Rows.Count > 0)
                        {
                            dataGridView1.Columns["YontemAdi"].HeaderText = "Bütçe Türü";
                            dataGridView1.Columns["ButceMiktari"].HeaderText = "Miktar";
                            dataGridView1.Columns["ID"].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void FormButceListele_Load(object sender, EventArgs e)
        {
            listele();
        }

        private void buttonIptal_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Lütfen silinecek bir kayıt seçin.");
                    return;
                }

                int secilenId = Convert.ToInt32(
                    dataGridView1.CurrentRow.Cells["ID"].Value);

                using (SQLiteConnection baglanti = VeriTi.Baglan())
                {
                    baglanti.Open();

                    string deleteQuery = "DELETE FROM Butceler WHERE ID = @id";

                    using (SQLiteCommand cmd = new SQLiteCommand(deleteQuery, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@id", secilenId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Bütçe silindi.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}