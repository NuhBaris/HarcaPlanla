using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Windows.Forms.DataVisualization.Charting;

namespace HarcaPlanla
{
    public partial class FormRaporlar : Form
    {
        public FormRaporlar()
        {
            InitializeComponent();
        }

        VeriTi VeriTi = new VeriTi();

        private void FormRaporlar_Load(object sender, EventArgs e)
        {
            try
            {
                using (SQLiteConnection baglanti = VeriTi.Baglan())
                {
                    baglanti.Open();

                    int kullaniciId = 0;

                    // Kullanıcı ID al
                    string kullaniciQuery = "SELECT ID FROM Kullanicilar WHERE KullaniciAdi = @ad";
                    using (SQLiteCommand cmd = new SQLiteCommand(kullaniciQuery, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@ad", ClassKullanici.KullaniciAdi);
                        var sonuc = cmd.ExecuteScalar();
                        if (sonuc != null)
                            kullaniciId = Convert.ToInt32(sonuc);
                    }

                    if (kullaniciId == 0)
                    {
                        MessageBox.Show("Kullanıcı bulunamadı.");
                        return;
                    }

                    // GELİR & HARCAMA TOPLAM
                    decimal gelirToplam = 0;
                    decimal harcamaToplam = 0;

                    using (SQLiteCommand gelirCmd = new SQLiteCommand(
                        "SELECT IFNULL(SUM(Tutar),0) FROM Gelirler WHERE KullaniciID=@id", baglanti))
                    {
                        gelirCmd.Parameters.AddWithValue("@id", kullaniciId);
                        gelirToplam = Convert.ToDecimal(gelirCmd.ExecuteScalar());
                    }

                    using (SQLiteCommand harcamaCmd = new SQLiteCommand(
                        "SELECT IFNULL(SUM(Tutar),0) FROM Harcamalar WHERE KullaniciID=@id", baglanti))
                    {
                        harcamaCmd.Parameters.AddWithValue("@id", kullaniciId);
                        harcamaToplam = Convert.ToDecimal(harcamaCmd.ExecuteScalar());
                    }

                    // PASTA GRAFİĞİ
                    chart1.Series.Clear();
                    chart1.ChartAreas.Clear();
                    chart1.ChartAreas.Add("MainArea");

                    Series pieSeries = new Series("Gelir-Harcama");
                    pieSeries.ChartType = SeriesChartType.Pie;

                    pieSeries.Points.AddXY("Gelir", gelirToplam);
                    pieSeries.Points.AddXY("Harcama", harcamaToplam);

                    chart1.Series.Add(pieSeries);
                    chart1.Legends.Clear();
                    chart1.Legends.Add(new Legend("Legend1"));
                    chart1.Legends[0].Docking = Docking.Bottom;

                    // BÜTÇE COLUMN GRAFİĞİ
                    chart2.Series.Clear();
                    chart2.ChartAreas.Clear();
                    chart2.ChartAreas.Add("MainArea");

                    Series columnSeries = new Series("Kalan Bütçeler");
                    columnSeries.ChartType = SeriesChartType.Column;

                    string butceQuery = @"
                        SELECT o.YontemAdi, IFNULL(SUM(b.ButceMiktari),0) AS ToplamButce
                        FROM Butceler b
                        JOIN OdemeYontemleri o ON b.OdemeYontemiID = o.ID
                        WHERE b.KullaniciID = @id
                        GROUP BY o.YontemAdi";

                    using (SQLiteCommand butceCmd = new SQLiteCommand(butceQuery, baglanti))
                    {
                        butceCmd.Parameters.AddWithValue("@id", kullaniciId);

                        using (SQLiteDataReader reader = butceCmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                columnSeries.Points.AddXY(
                                    reader["YontemAdi"].ToString(),
                                    Convert.ToDecimal(reader["ToplamButce"])
                                );
                            }
                        }
                    }

                    chart2.Series.Add(columnSeries);

                    // EN BÜYÜK HARCAMA
                    string harcamaMaxQuery = @"
                        SELECT h.Tutar, k.KategoriAdi, h.Tarih, o.YontemAdi
                        FROM Harcamalar h
                        JOIN Kategoriler k ON h.KategoriID = k.ID
                        JOIN OdemeYontemleri o ON h.OdemeYontemiID = o.ID
                        WHERE h.KullaniciID = @id
                        ORDER BY h.Tutar DESC
                        LIMIT 1";

                    using (SQLiteCommand maxHarcamaCmd = new SQLiteCommand(harcamaMaxQuery, baglanti))
                    {
                        maxHarcamaCmd.Parameters.AddWithValue("@id", kullaniciId);

                        using (SQLiteDataReader dr = maxHarcamaCmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                labelTutarH.Text = dr["Tutar"] + " ₺";
                                labelKategoriH.Text = dr["KategoriAdi"].ToString();
                                labelTarihH.Text = Convert.ToDateTime(dr["Tarih"]).ToShortDateString();
                                labelYontemH.Text = dr["YontemAdi"].ToString();
                            }
                            else
                            {
                                labelTutarH.Text = "-";
                                labelKategoriH.Text = "-";
                                labelTarihH.Text = "-";
                                labelYontemH.Text = "-";
                            }
                        }
                    }

                    // EN BÜYÜK GELİR
                    string gelirMaxQuery = @"
                        SELECT g.Tutar, k.KategoriAdi, g.Tarih, o.YontemAdi
                        FROM Gelirler g
                        JOIN Kategoriler k ON g.KategoriID = k.ID
                        JOIN OdemeYontemleri o ON g.OdemeYontemiID = o.ID
                        WHERE g.KullaniciID = @id
                        ORDER BY g.Tutar DESC
                        LIMIT 1";

                    using (SQLiteCommand maxGelirCmd = new SQLiteCommand(gelirMaxQuery, baglanti))
                    {
                        maxGelirCmd.Parameters.AddWithValue("@id", kullaniciId);

                        using (SQLiteDataReader dr = maxGelirCmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                labelTutarG.Text = dr["Tutar"] + " ₺";
                                labelKategoriG.Text = dr["KategoriAdi"].ToString();
                                labelTarihG.Text = Convert.ToDateTime(dr["Tarih"]).ToShortDateString();
                                labelYontemG.Text = dr["YontemAdi"].ToString();
                            }
                            else
                            {
                                labelTutarG.Text = "-";
                                labelKategoriG.Text = "-";
                                labelTarihG.Text = "-";
                                labelYontemG.Text = "-";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}