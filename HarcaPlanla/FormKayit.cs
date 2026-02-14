using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Security.Cryptography;

namespace HarcaPlanla
{
    public partial class FormKayit : Form
    {
        public FormKayit()
        {
            InitializeComponent();
        }

        VeriTi VeriTi = new VeriTi();

        // ========================
        // TEMİZLE
        // ========================
        public void temizle()
        {
            textBoxS.Clear();
            textBoxST.Clear();
            textBoxKullanici.Clear();
            textBoxEposta.Clear();
        }

        // ========================
        // EMAIL KONTROL
        // ========================
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        // ========================
        // SHA256 HASH
        // ========================
        private string HashSifre(string sifre)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(sifre));
                return Convert.ToBase64String(bytes);
            }
        }

        // ========================
        // KAYIT OL
        // ========================
        private void buttonKayitOl_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBoxS.Text != textBoxST.Text)
                {
                    MessageBox.Show("Şifreler uyuşmuyor.");
                    return;
                }

                if (!IsValidEmail(textBoxEposta.Text))
                {
                    MessageBox.Show("Geçerli bir e-posta giriniz.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxKullanici.Text) ||
                    string.IsNullOrWhiteSpace(textBoxS.Text))
                {
                    MessageBox.Show("Boş alan bırakmayınız.");
                    return;
                }

                using (SQLiteConnection baglanti = VeriTi.Baglan())
                {
                    baglanti.Open();

                    using (SQLiteTransaction transaction = baglanti.BeginTransaction())
                    {
                        try
                        {
                            // Kullanıcı adı veya email kontrol
                            string kontrolQuery =
                                "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @ad OR Email = @mail";

                            using (SQLiteCommand kontrolCmd = new SQLiteCommand(kontrolQuery, baglanti))
                            {
                                kontrolCmd.Parameters.AddWithValue("@ad", textBoxKullanici.Text);
                                kontrolCmd.Parameters.AddWithValue("@mail", textBoxEposta.Text);

                                long varMi = (long)kontrolCmd.ExecuteScalar();

                                if (varMi > 0)
                                {
                                    MessageBox.Show("Kullanıcı adı veya email zaten kayıtlı.");
                                    return;
                                }
                            }

                            // Kullanıcı ekle
                            string insertQuery = @"INSERT INTO Kullanicilar
                                (KullaniciAdi, Email, Sifre)
                                VALUES (@KullaniciAdi, @Email, @Sifre)";

                            long yeniKullaniciId;

                            using (SQLiteCommand cmd = new SQLiteCommand(insertQuery, baglanti))
                            {
                                cmd.Parameters.AddWithValue("@KullaniciAdi", textBoxKullanici.Text);
                                cmd.Parameters.AddWithValue("@Email", textBoxEposta.Text);
                                cmd.Parameters.AddWithValue("@Sifre", HashSifre(textBoxS.Text));

                                cmd.ExecuteNonQuery();
                                yeniKullaniciId = baglanti.LastInsertRowId;
                            }

                            // Tüm ödeme yöntemlerine 0 bütçe oluştur
                            string odemeQuery = "SELECT ID FROM OdemeYontemleri";

                            using (SQLiteCommand odemeCmd = new SQLiteCommand(odemeQuery, baglanti))
                            using (SQLiteDataReader reader = odemeCmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    int oid = reader.GetInt32(0);

                                    string butceInsert = @"INSERT INTO Butceler
                                        (OdemeYontemiID, KullaniciID, ButceMiktari)
                                        VALUES (@oid, @kid, 0)";

                                    using (SQLiteCommand butceCmd = new SQLiteCommand(butceInsert, baglanti))
                                    {
                                        butceCmd.Parameters.AddWithValue("@oid", oid);
                                        butceCmd.Parameters.AddWithValue("@kid", yeniKullaniciId);
                                        butceCmd.ExecuteNonQuery();
                                    }
                                }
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

                temizle();

                MessageBox.Show("Başarıyla kayıt olundu.",
                                "Bilgi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        // ========================
        // CANLI KONTROLLER
        // ========================
        private void textBoxEposta_TextChanged(object sender, EventArgs e)
        {
            textBoxEposta.BackColor =
                IsValidEmail(textBoxEposta.Text)
                ? Color.White
                : Color.MistyRose;
        }

        private void checkBoxSifreGoz_CheckedChanged(object sender, EventArgs e)
        {
            textBoxS.PasswordChar =
                checkBoxSifreGoz.Checked ? '*' : '\0';
        }

        private void checkBoxTSifreGoz_CheckedChanged(object sender, EventArgs e)
        {
            textBoxST.PasswordChar =
                checkBoxTSifreGoz.Checked ? '*' : '\0';
        }

        private void textBoxST_TextChanged(object sender, EventArgs e)
        {
            textBoxST.BackColor =
                textBoxST.Text == textBoxS.Text
                ? Color.White
                : Color.MistyRose;
        }

        private void textBoxS_TextChanged(object sender, EventArgs e)
        {
            textBoxST_TextChanged(sender, e);
        }

        private void FormKayit_Load(object sender, EventArgs e)
        {
            checkBoxSifreGoz.Checked = true;
            checkBoxTSifreGoz.Checked = true;
        }
    }
}