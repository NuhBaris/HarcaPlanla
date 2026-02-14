using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace HarcaPlanla
{
    public partial class FormGelirler : Form
    {
        public FormGelirler()
        {
            InitializeComponent();
        }
        string baglantiCumlesi;
        SQLiteConnection baglanti;
        SQLiteCommand komut;
        VeriTi VeriTi = new VeriTi();
        private void FormGelirler_Load(object sender, EventArgs e)
        {
            try
            {
                if (baglanti == null)
                {
                    baglanti = VeriTi.Baglan();
                }
                if (baglanti.State == ConnectionState.Closed)
                {
                    baglanti.Open();
                }
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT ID, KategoriAdi FROM Kategoriler where KategoriTuru = 'Gelir'", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboBoxKategori.DataSource = dt;
                comboBoxKategori.DisplayMember = "KategoriAdi";
                comboBoxKategori.ValueMember = "ID";
                comboBoxKategori.SelectedItem = null;

                SQLiteDataAdapter da2 = new SQLiteDataAdapter("SELECT ID, YontemAdi FROM OdemeYontemleri", baglanti);
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);
                comboBoxOdemeYontemleri.DataSource = dt2;
                comboBoxOdemeYontemleri.DisplayMember = "YontemAdi";
                comboBoxOdemeYontemleri.ValueMember = "ID";
                comboBoxOdemeYontemleri.SelectedItem = null;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void buttonIptal_Click(object sender, EventArgs e)
        {
            temizle();
        }

        public void temizle()
        {
            comboBoxKategori.SelectedItem = null;            
            richTextBox1.Clear();
            dateTimePicker1.Value = DateTime.Now;
            comboBoxOdemeYontemleri.SelectedItem = null;
            maskedTextBoxTutar.Clear();
        }



        private void buttonEkle2_Click(object sender, EventArgs e)
        {
            try
            {
                using (SQLiteConnection baglanti = VeriTi.Baglan())
                {
                    baglanti.Open();

                    using (SQLiteTransaction transaction = baglanti.BeginTransaction())
                    {
                        int kullaniciId = 0;

                        string kullaniciQuery = "SELECT ID FROM Kullanicilar WHERE KullaniciAdi = @ad";
                        using (SQLiteCommand cmd = new SQLiteCommand(kullaniciQuery, baglanti))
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

                        if (comboBoxKategori.SelectedValue == null ||
                            comboBoxOdemeYontemleri.SelectedValue == null)
                        {
                            MessageBox.Show("Kategori ve ödeme yöntemi seçmelisiniz.");
                            return;
                        }

                        if (!decimal.TryParse(maskedTextBoxTutar.Text, out decimal tutar) || tutar <= 0)
                        {
                            MessageBox.Show("Geçerli bir tutar giriniz.");
                            return;
                        }

                        // GELİR EKLE
                        string insertGelir = @"INSERT INTO Gelirler
                    (Tarih, KategoriID, KullaniciID, Tutar, Aciklama, OdemeYontemiID)
                    VALUES (@Tarih, @KategoriID, @KullaniciID, @Tutar, @Aciklama, @OdemeYontemiID)";

                        using (SQLiteCommand cmdInsert = new SQLiteCommand(insertGelir, baglanti))
                        {
                            cmdInsert.Parameters.AddWithValue("@Tarih", dateTimePicker1.Value);
                            cmdInsert.Parameters.AddWithValue("@KategoriID", comboBoxKategori.SelectedValue);
                            cmdInsert.Parameters.AddWithValue("@KullaniciID", kullaniciId);
                            cmdInsert.Parameters.AddWithValue("@Tutar", tutar);
                            cmdInsert.Parameters.AddWithValue("@Aciklama", richTextBox1.Text);
                            cmdInsert.Parameters.AddWithValue("@OdemeYontemiID", comboBoxOdemeYontemleri.SelectedValue);
                            cmdInsert.ExecuteNonQuery();
                        }

                        // BÜTÇE GÜNCELLE
                        string updateButce = @"UPDATE Butceler
                    SET ButceMiktari = ButceMiktari + @Tutar
                    WHERE KullaniciID = @kullaniciID
                    AND OdemeYontemiID = @OdemeYontemiID";

                        using (SQLiteCommand cmdUpdate = new SQLiteCommand(updateButce, baglanti))
                        {
                            cmdUpdate.Parameters.AddWithValue("@Tutar", tutar);
                            cmdUpdate.Parameters.AddWithValue("@kullaniciID", kullaniciId);
                            cmdUpdate.Parameters.AddWithValue("@OdemeYontemiID", comboBoxOdemeYontemleri.SelectedValue);

                            if (cmdUpdate.ExecuteNonQuery() == 0)
                            {
                                MessageBox.Show("Seçili ödeme yöntemi için bütçe bulunamadı.");
                                transaction.Rollback();
                                return;
                            }
                        }

                        transaction.Commit();
                    }
                }

                temizle();
                MessageBox.Show("Gelir başarıyla eklendi.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonIptal2_Click(object sender, EventArgs e)
        {
            temizle();
        }
    }
}
