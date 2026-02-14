using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HarcaPlanla
{
    public partial class FormHarcamalar : Form
    {
        public FormHarcamalar()
        {
            InitializeComponent();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            
            
        }
        string baglantiCumlesi;
        SQLiteConnection baglanti;
        SQLiteCommand komut;
        VeriTi VeriTi = new VeriTi();
        private void buttonIptal_Click(object sender, EventArgs e)
        {
            temizle();
        }

        public void temizle()
        {
            comboBoxKategori.SelectedItem = null;
            comboBoxOdemeYontemleri.SelectedItem = null;
            richTextBox1.Clear();
            dateTimePicker1.Value = DateTime.Now;
            maskedTextBoxTutar.Clear();
        }

        private void buttonEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxKategori.SelectedValue == null ||
                    comboBoxOdemeYontemleri.SelectedValue == null)
                {
                    MessageBox.Show("Kategori ve ödeme yöntemi seçmelisiniz.");
                    return;
                }

                if (!decimal.TryParse(maskedTextBoxTutar.Text, out decimal tutar))
                {
                    MessageBox.Show("Geçerli bir tutar giriniz.");
                    return;
                }

                using (SQLiteConnection baglanti = VeriTi.Baglan())
                {
                    baglanti.Open();

                    using (SQLiteTransaction transaction = baglanti.BeginTransaction())
                    {
                        try
                        {
                            // Kullanıcı ID
                            int kullaniciId = 0;
                            string queryUser = "SELECT ID FROM Kullanicilar WHERE KullaniciAdi = @ad";

                            using (SQLiteCommand komut = new SQLiteCommand(queryUser, baglanti))
                            {
                                komut.Parameters.AddWithValue("@ad", ClassKullanici.KullaniciAdi);
                                var sonuc = komut.ExecuteScalar();

                                if (sonuc == null)
                                {
                                    MessageBox.Show("Kullanıcı bulunamadı.");
                                    return;
                                }

                                kullaniciId = Convert.ToInt32(sonuc);
                            }

                            // Bütçe kontrol
                            decimal mevcutButce = 0;
                            string queryButce = @"SELECT ButceMiktari 
                                          FROM butceler 
                                          WHERE KullaniciID = @kullaniciID 
                                          AND OdemeYontemiID = @odemeYontemiID";

                            using (SQLiteCommand komut = new SQLiteCommand(queryButce, baglanti))
                            {
                                komut.Parameters.AddWithValue("@kullaniciID", kullaniciId);
                                komut.Parameters.AddWithValue("@odemeYontemiID", comboBoxOdemeYontemleri.SelectedValue);

                                var sonuc = komut.ExecuteScalar();
                                if (sonuc == null)
                                {
                                    MessageBox.Show("Bu ödeme yöntemi için bütçe yok.");
                                    return;
                                }

                                mevcutButce = Convert.ToDecimal(sonuc);
                            }

                            if (mevcutButce < tutar)
                            {
                                MessageBox.Show("Bütçe yetersiz.");
                                return;
                            }

                            // Harcama ekle
                            string insertQuery = @"INSERT INTO harcamalar
                                           (Tarih,KategoriID,KullaniciID,Tutar,Aciklama,OdemeYontemiID)
                                           VALUES(@Tarih,@KategoriID,@KullaniciID,@Tutar,@Aciklama,@OdemeYontemiID)";

                            using (SQLiteCommand komut = new SQLiteCommand(insertQuery, baglanti))
                            {
                                komut.Parameters.AddWithValue("@Tarih", dateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                                komut.Parameters.AddWithValue("@KategoriID", comboBoxKategori.SelectedValue);
                                komut.Parameters.AddWithValue("@KullaniciID", kullaniciId);
                                komut.Parameters.AddWithValue("@Tutar", tutar);
                                komut.Parameters.AddWithValue("@Aciklama", richTextBox1.Text);
                                komut.Parameters.AddWithValue("@OdemeYontemiID", comboBoxOdemeYontemleri.SelectedValue);

                                komut.ExecuteNonQuery();
                            }

                            // Bütçe düş
                            string updateQuery = @"UPDATE butceler 
                                           SET ButceMiktari = @kalan 
                                           WHERE KullaniciID = @kullaniciID 
                                           AND OdemeYontemiID = @OdemeYontemiID";

                            using (SQLiteCommand komut = new SQLiteCommand(updateQuery, baglanti))
                            {
                                komut.Parameters.AddWithValue("@kalan", mevcutButce - tutar);
                                komut.Parameters.AddWithValue("@kullaniciID", kullaniciId);
                                komut.Parameters.AddWithValue("@OdemeYontemiID", comboBoxOdemeYontemleri.SelectedValue);

                                komut.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show("Harcama eklendi.",
                                            "Bilgi",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Information);

                            temizle();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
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

        private void FormHarcamalar_Load(object sender, EventArgs e)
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
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT ID, KategoriAdi FROM Kategoriler where KategoriTuru = 'Gider'", baglanti);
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
    }
}
