using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Data.SQLite;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HarcaPlanla
{
    public partial class FormGirisYap : Form
    {
        public FormGirisYap()
        {
            InitializeComponent();
        }

        string baglantiCumlesi;
        SQLiteConnection baglanti;
        SQLiteCommand komut;
        VeriTi VeriTi = new VeriTi();

        private string HashSifre(string sifre)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(sifre));
                return Convert.ToBase64String(bytes);
            }
        }

        private void buttonGiris_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxKE.Text) ||
                    string.IsNullOrWhiteSpace(textBoxS.Text))
                {
                    MessageBox.Show("Hatalı Bilgi Girişi Yapıldı",
                                    "Hata",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    return;
                }

                using (SQLiteConnection baglanti = VeriTi.Baglan())
                {
                    baglanti.Open();

                    string query = @"SELECT * 
                 FROM Kullanicilar 
                 WHERE (KullaniciAdi = @kullaniciAdi 
                        OR Email = @email) 
                 AND Sifre = @sifre";

                    using (SQLiteCommand komut = new SQLiteCommand(query, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kullaniciAdi", textBoxKE.Text);
                        komut.Parameters.AddWithValue("@email", textBoxKE.Text);
                        komut.Parameters.AddWithValue("@sifre", HashSifre(textBoxS.Text));

                        using (SQLiteDataReader reader = komut.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                ClassKullanici.KullaniciAdi = reader["KullaniciAdi"].ToString();

                                FormAnaMenü formAnaMenü = new FormAnaMenü();
                                formAnaMenü.Show();
                                
                                if (this.Owner != null)
                                {
                                    this.Owner.Hide();
                                }

                                this.Close(); 
                            }
                            else
                            {
                                MessageBox.Show("Giriş Başarısız",
                                                "Bilgi",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Warning);
                            }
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

        private void FormGirisYap_Load(object sender, EventArgs e)
        {
            
        }
    }
}
