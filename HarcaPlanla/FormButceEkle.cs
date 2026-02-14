using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;

namespace HarcaPlanla
{
    public partial class FormButceEkle : Form
    {
        VeriTi veriTi = new VeriTi();
        SQLiteConnection baglanti;

        public FormButceEkle()
        {
            InitializeComponent();
        }

        private void FormButceEkle_Load(object sender, EventArgs e)
        {
            try
            {
                baglanti = veriTi.Baglan();
                baglanti.Open();

                SQLiteDataAdapter da = new SQLiteDataAdapter(
                    "SELECT ID, YontemAdi FROM OdemeYontemleri",
                    baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBoxTuru.DataSource = dt;
                comboBoxTuru.DisplayMember = "YontemAdi";
                comboBoxTuru.ValueMember = "ID";
                comboBoxTuru.SelectedIndex = -1;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonIptal_Click(object sender, EventArgs e)
        {
            maskedTextBoxTutar.Clear();
            comboBoxTuru.SelectedIndex = -1;
        }

        private void buttonEkle_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti = veriTi.Baglan();
                baglanti.Open();

                // Kullanıcı ID çek
                int kullaniciId = 0;
                string kullaniciQuery =
                    "SELECT ID FROM Kullanicilar WHERE KullaniciAdi = @ad";

                using (SQLiteCommand cmdKullanici =
                    new SQLiteCommand(kullaniciQuery, baglanti))
                {
                    cmdKullanici.Parameters.AddWithValue("@ad",
                        ClassKullanici.KullaniciAdi);

                    var sonuc = cmdKullanici.ExecuteScalar();

                    if (sonuc == null)
                    {
                        MessageBox.Show("Kullanıcı bulunamadı.",
                            "Hata",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    kullaniciId = Convert.ToInt32(sonuc);
                }

                if (comboBoxTuru.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen ödeme yöntemi seçiniz.",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(maskedTextBoxTutar.Text,
                    out decimal eklenecekTutar))
                {
                    MessageBox.Show("Geçerli bir tutar giriniz.",
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                int odemeYontemiId =
                    Convert.ToInt32(comboBoxTuru.SelectedValue);

                // Önce UPDATE dene
                string updateQuery = @"
                    UPDATE Butceler
                    SET ButceMiktari = ButceMiktari + @miktar
                    WHERE OdemeYontemiID = @oid
                    AND KullaniciID = @kid";

                using (SQLiteCommand cmdUpdate =
                    new SQLiteCommand(updateQuery, baglanti))
                {
                    cmdUpdate.Parameters.AddWithValue("@oid",
                        odemeYontemiId);
                    cmdUpdate.Parameters.AddWithValue("@kid",
                        kullaniciId);
                    cmdUpdate.Parameters.AddWithValue("@miktar",
                        eklenecekTutar);

                    int etkilenenSatir =
                        cmdUpdate.ExecuteNonQuery();

                    // Eğer kayıt yoksa INSERT yap
                    if (etkilenenSatir == 0)
                    {
                        string insertQuery = @"
                            INSERT INTO Butceler
                            (KullaniciID, ButceMiktari, OdemeYontemiID)
                            VALUES (@kid, @miktar, @oid)";

                        using (SQLiteCommand cmdInsert =
                            new SQLiteCommand(insertQuery, baglanti))
                        {
                            cmdInsert.Parameters.AddWithValue("@kid",
                                kullaniciId);
                            cmdInsert.Parameters.AddWithValue("@miktar",
                                eklenecekTutar);
                            cmdInsert.Parameters.AddWithValue("@oid",
                                odemeYontemiId);

                            cmdInsert.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Bütçeniz başarıyla güncellendi.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                maskedTextBoxTutar.Clear();
                comboBoxTuru.SelectedIndex = -1;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}