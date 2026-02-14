using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;

namespace HarcaPlanla
{
    public partial class FormHarcamaListele : Form
    {
        public FormHarcamaListele()
        {
            InitializeComponent();
        }

        VeriTi VeriTi = new VeriTi();

        // =======================
        // LİSTELE
        // =======================
        public void listele()
        {
            try
            {
                using (SQLiteConnection baglanti = VeriTi.Baglan())
                {
                    baglanti.Open();

                    int kullaniciId = KullaniciIdGetir(baglanti);
                    if (kullaniciId == 0) return;

                    string query = @"SELECT h.ID, h.Tarih, k.KategoriAdi,
                                     o.YontemAdi, h.Tutar, h.Aciklama
                                     FROM Harcamalar h
                                     JOIN Kategoriler k ON h.KategoriID = k.ID
                                     JOIN OdemeYontemleri o ON h.OdemeYontemiID = o.ID
                                     WHERE h.KullaniciID = @kullaniciID";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@kullaniciID", kullaniciId);

                        SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dataGridView1.DataSource = dt;

                        if (dt.Rows.Count > 0)
                        {
                            dataGridView1.Columns["ID"].Visible = false;
                            dataGridView1.Columns["KategoriAdi"].HeaderText = "Kategori";
                            dataGridView1.Columns["YontemAdi"].HeaderText = "Ödeme Yöntemi";
                            dataGridView1.Columns["Aciklama"].HeaderText = "Açıklama";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        // =======================
        // KULLANICI ID GETİR
        // =======================
        private int KullaniciIdGetir(SQLiteConnection baglanti)
        {
            string query = "SELECT ID FROM Kullanicilar WHERE KullaniciAdi = @ad";

            using (SQLiteCommand cmd = new SQLiteCommand(query, baglanti))
            {
                cmd.Parameters.AddWithValue("@ad", ClassKullanici.KullaniciAdi);
                var sonuc = cmd.ExecuteScalar();

                if (sonuc == null)
                {
                    MessageBox.Show("Kullanıcı bulunamadı.");
                    return 0;
                }

                return Convert.ToInt32(sonuc);
            }
        }

        private void FormHarcamaListele_Load(object sender, EventArgs e)
        {
            listele();
        }

        // =======================
        // SİL BUTONU
        // =======================
        private void buttonIptal_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Silinecek kayıt seçiniz.");
                    return;
                }

                using (SQLiteConnection baglanti = VeriTi.Baglan())
                {
                    baglanti.Open();

                    using (SQLiteTransaction transaction = baglanti.BeginTransaction())
                    {
                        try
                        {
                            int harcamaId = Convert.ToInt32(
                                dataGridView1.CurrentRow.Cells["ID"].Value);

                            int kullaniciId = KullaniciIdGetir(baglanti);
                            if (kullaniciId == 0) return;

                            decimal tutar = 0;
                            int odemeYontemiId = 0;

                            // Harcama bilgisi al
                            string selectQuery = "SELECT Tutar, OdemeYontemiID FROM Harcamalar WHERE ID = @id";

                            using (SQLiteCommand cmd = new SQLiteCommand(selectQuery, baglanti))
                            {
                                cmd.Parameters.AddWithValue("@id", harcamaId);

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        tutar = Convert.ToDecimal(reader["Tutar"]);
                                        odemeYontemiId = Convert.ToInt32(reader["OdemeYontemiID"]);
                                    }
                                }
                            }

                            // Bütçeyi geri artır
                            string updateQuery = @"UPDATE Butceler
                                           SET ButceMiktari = ButceMiktari + @tutar
                                           WHERE KullaniciID = @kid
                                           AND OdemeYontemiID = @oid";

                            using (SQLiteCommand cmd = new SQLiteCommand(updateQuery, baglanti))
                            {
                                cmd.Parameters.AddWithValue("@tutar", tutar);
                                cmd.Parameters.AddWithValue("@kid", kullaniciId);
                                cmd.Parameters.AddWithValue("@oid", odemeYontemiId);
                                cmd.ExecuteNonQuery();
                            }

                            // Harcamayı sil
                            string deleteQuery = "DELETE FROM Harcamalar WHERE ID = @id";

                            using (SQLiteCommand cmd = new SQLiteCommand(deleteQuery, baglanti))
                            {
                                cmd.Parameters.AddWithValue("@id", harcamaId);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                listele();

                MessageBox.Show("Harcama silindi ve bütçe güncellendi.",
                                "Bilgi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        // =======================
        // ARAMA
        // =======================
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SQLiteConnection baglanti = VeriTi.Baglan())
                {
                    baglanti.Open();

                    int kullaniciId = KullaniciIdGetir(baglanti);
                    if (kullaniciId == 0) return;

                    string query = @"SELECT h.ID, h.Tarih, k.KategoriAdi,
                                     o.YontemAdi, h.Tutar, h.Aciklama
                                     FROM Harcamalar h
                                     JOIN Kategoriler k ON h.KategoriID = k.ID
                                     JOIN OdemeYontemleri o ON h.OdemeYontemiID = o.ID
                                     WHERE h.KullaniciID = @kid
                                     AND k.KategoriAdi LIKE @arama";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@kid", kullaniciId);
                        cmd.Parameters.AddWithValue("@arama", "%" + textBox1.Text + "%");

                        SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }
    }
}