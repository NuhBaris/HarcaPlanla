using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;

namespace HarcaPlanla
{
    public partial class FormGelirListele : Form
    {
        public FormGelirListele()
        {
            InitializeComponent();
        }

        SQLiteConnection baglanti;
        SQLiteCommand komut;
        VeriTi VeriTi = new VeriTi();

        int kullaniciId = 0;

        private void kullaniciIdGetir()
        {
            if (baglanti == null)
                baglanti = VeriTi.Baglan();

            if (baglanti.State == ConnectionState.Closed)
                baglanti.Open();

            string query = "SELECT ID FROM Kullanicilar WHERE KullaniciAdi = @ad";
            komut = new SQLiteCommand(query, baglanti);
            komut.Parameters.AddWithValue("@ad", ClassKullanici.KullaniciAdi);

            var sonuc = komut.ExecuteScalar();
            if (sonuc != null)
                kullaniciId = Convert.ToInt32(sonuc);
        }

        public void listele()
        {
            try
            {
                kullaniciIdGetir();

                string query = @"SELECT g.ID,
                                        g.Tarih,
                                        k.KategoriAdi,
                                        g.Tutar,
                                        g.Aciklama,
                                        o.YontemAdi
                                 FROM gelirler g
                                 JOIN Kategoriler k ON g.KategoriID = k.ID
                                 JOIN OdemeYontemleri o ON g.OdemeYontemiID = o.ID
                                 WHERE g.KullaniciID = @kullaniciID";

                komut = new SQLiteCommand(query, baglanti);
                komut.Parameters.AddWithValue("@kullaniciID", kullaniciId);

                SQLiteDataAdapter adapte = new SQLiteDataAdapter(komut);
                DataTable dt = new DataTable();
                adapte.Fill(dt);

                dataGridView1.DataSource = dt;

                if (dataGridView1.Columns["KategoriAdi"] != null)
                    dataGridView1.Columns["KategoriAdi"].HeaderText = "Kategori";

                if (dataGridView1.Columns["Aciklama"] != null)
                    dataGridView1.Columns["Aciklama"].HeaderText = "Açıklama";

                if (dataGridView1.Columns["YontemAdi"] != null)
                    dataGridView1.Columns["YontemAdi"].HeaderText = "Alma Yöntemi";

                if (dataGridView1.Columns["ID"] != null)
                    dataGridView1.Columns["ID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (baglanti != null && baglanti.State == ConnectionState.Open)
                    baglanti.Close();
            }
        }

        private void buttonIptal_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Lütfen silinecek geliri seçiniz.");
                    return;
                }

                int gelirId = Convert.ToInt32(
                    dataGridView1.CurrentRow.Cells["ID"].Value);

                using (SQLiteConnection baglanti = VeriTi.Baglan())
                {
                    baglanti.Open();

                    using (SQLiteTransaction transaction = baglanti.BeginTransaction())
                    {
                        int kullaniciId = 0;

                        // Kullanıcı ID
                        using (SQLiteCommand cmd = new SQLiteCommand(
                            "SELECT ID FROM Kullanicilar WHERE KullaniciAdi=@ad",
                            baglanti))
                        {
                            cmd.Parameters.AddWithValue("@ad", ClassKullanici.KullaniciAdi);
                            var sonuc = cmd.ExecuteScalar();

                            if (sonuc == null)
                            {
                                MessageBox.Show("Kullanıcı bulunamadı.");
                                return;
                            }

                            kullaniciId = Convert.ToInt32(sonuc);
                        }

                        decimal tutar = 0;
                        int odemeYontemiId = 0;

                        // Gelir bilgisi al
                        using (SQLiteCommand cmd = new SQLiteCommand(
                            "SELECT Tutar, OdemeYontemiID FROM Gelirler WHERE ID=@id",
                            baglanti))
                        {
                            cmd.Parameters.AddWithValue("@id", gelirId);

                            using (SQLiteDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    tutar = Convert.ToDecimal(reader["Tutar"]);
                                    odemeYontemiId = Convert.ToInt32(reader["OdemeYontemiID"]);
                                }
                            }
                        }

                        // Bütçe güncelle
                        using (SQLiteCommand cmd = new SQLiteCommand(
                            @"UPDATE Butceler 
                      SET ButceMiktari = ButceMiktari - @tutar
                      WHERE OdemeYontemiID = @oid
                      AND KullaniciID = @kid",
                            baglanti))
                        {
                            cmd.Parameters.AddWithValue("@tutar", tutar);
                            cmd.Parameters.AddWithValue("@oid", odemeYontemiId);
                            cmd.Parameters.AddWithValue("@kid", kullaniciId);

                            cmd.ExecuteNonQuery();
                        }

                        // Geliri sil
                        using (SQLiteCommand cmd = new SQLiteCommand(
                            "DELETE FROM Gelirler WHERE ID=@id",
                            baglanti))
                        {
                            cmd.Parameters.AddWithValue("@id", gelirId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show("Gelir silindi ve bütçe güncellendi.",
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                kullaniciIdGetir();

                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                string query = @"SELECT g.ID,
                                        g.Tarih,
                                        k.KategoriAdi,
                                        g.Tutar,
                                        g.Aciklama
                                 FROM gelirler g
                                 JOIN Kategoriler k ON g.KategoriID = k.ID
                                 WHERE g.KullaniciID = @kullaniciID
                                 AND k.KategoriAdi LIKE @arama";

                komut = new SQLiteCommand(query, baglanti);
                komut.Parameters.AddWithValue("@kullaniciID", kullaniciId);
                komut.Parameters.AddWithValue("@arama", "%" + textBox1.Text + "%");

                SQLiteDataAdapter adapte = new SQLiteDataAdapter(komut);
                DataTable dt = new DataTable();
                adapte.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (baglanti != null && baglanti.State == ConnectionState.Open)
                    baglanti.Close();
            }
        }

        private void FormGelirListele_Load(object sender, EventArgs e)
        {
            listele();
        }
    }
}