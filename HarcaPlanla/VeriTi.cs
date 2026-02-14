using System;
using System.Data.SQLite;
using System.IO;

namespace HarcaPlanla
{
    internal class VeriTi
    {
        private string dbYolu = "HarcaPlanla.db";
        private string baglantiCumlesi;

        public VeriTi()
        {
            baglantiCumlesi = $"Data Source={dbYolu};Version=3;";

            if (!File.Exists(dbYolu))
            {
                SQLiteConnection.CreateFile(dbYolu);
                VeritabaniOlustur();
            }
        }

        public SQLiteConnection Baglan()
        {
            return new SQLiteConnection(baglantiCumlesi);
        }

        private void VeritabaniOlustur()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiCumlesi))
            {
                baglanti.Open();

                string sql = @"

                CREATE TABLE IF NOT EXISTS Kategoriler (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    KategoriAdi TEXT NOT NULL,
                    KategoriTuru TEXT NOT NULL DEFAULT 'Gider'
                    CHECK(KategoriTuru IN ('Gelir','Gider'))
                );

                CREATE TABLE IF NOT EXISTS Kullanicilar (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciAdi TEXT NOT NULL UNIQUE,
                    Email TEXT NOT NULL UNIQUE,
                    Sifre TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS OdemeYontemleri (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    YontemAdi TEXT NOT NULL,
                    Aciklama TEXT
                );

                CREATE TABLE IF NOT EXISTS Harcamalar (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Tarih TEXT NOT NULL,
                    KategoriID INTEGER NOT NULL,
                    KullaniciID INTEGER NOT NULL,
                    Tutar REAL NOT NULL,
                    Aciklama TEXT,
                    OdemeYontemiID INTEGER NOT NULL,
                    FOREIGN KEY (KategoriID) REFERENCES Kategoriler(ID),
                    FOREIGN KEY (KullaniciID) REFERENCES Kullanicilar(ID),
                    FOREIGN KEY (OdemeYontemiID) REFERENCES OdemeYontemleri(ID)
                );

                CREATE TABLE IF NOT EXISTS Butceler (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciID INTEGER NOT NULL,
                    ButceMiktari REAL NOT NULL,
                    OdemeYontemiID INTEGER NOT NULL,
                    FOREIGN KEY (KullaniciID) REFERENCES Kullanicilar(ID),
                    FOREIGN KEY (OdemeYontemiID) REFERENCES OdemeYontemleri(ID)
                );

                CREATE TABLE IF NOT EXISTS Gelirler (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Tarih TEXT NOT NULL,
                    KategoriID INTEGER NOT NULL,
                    KullaniciID INTEGER NOT NULL,
                    Tutar REAL NOT NULL,
                    Aciklama TEXT,
                    OdemeYontemiID INTEGER NOT NULL,
                    FOREIGN KEY (KategoriID) REFERENCES Kategoriler(ID),
                    FOREIGN KEY (KullaniciID) REFERENCES Kullanicilar(ID),
                    FOREIGN KEY (OdemeYontemiID) REFERENCES OdemeYontemleri(ID)
                );

                -- Ödeme yöntemleri
                INSERT INTO OdemeYontemleri (YontemAdi, Aciklama)
                SELECT 'Nakit', 'Elden ödeme'
                WHERE NOT EXISTS (SELECT 1 FROM OdemeYontemleri WHERE YontemAdi='Nakit');

                INSERT INTO OdemeYontemleri (YontemAdi, Aciklama)
                SELECT 'Kredi Kartı', 'VISA veya MasterCard ile'
                WHERE NOT EXISTS (SELECT 1 FROM OdemeYontemleri WHERE YontemAdi='Kredi Kartı');

                INSERT INTO OdemeYontemleri (YontemAdi, Aciklama)
                SELECT 'Banka Kartı', 'Banka hesap kartı ile'
                WHERE NOT EXISTS (SELECT 1 FROM OdemeYontemleri WHERE YontemAdi='Banka Kartı');

                INSERT INTO OdemeYontemleri (YontemAdi, Aciklama)
                SELECT 'Havale', 'Banka havalesi ile ödeme'
                WHERE NOT EXISTS (SELECT 1 FROM OdemeYontemleri WHERE YontemAdi='Havale');

                INSERT INTO OdemeYontemleri (YontemAdi, Aciklama)
                SELECT 'Mobil Ödeme', 'Telefon üzerinden yapılan ödeme'
                WHERE NOT EXISTS (SELECT 1 FROM OdemeYontemleri WHERE YontemAdi='Mobil Ödeme');

                INSERT INTO OdemeYontemleri (YontemAdi, Aciklama)
                SELECT 'Çek', 'Çek ile ödeme'
                WHERE NOT EXISTS (SELECT 1 FROM OdemeYontemleri WHERE YontemAdi='Çek');

                INSERT INTO OdemeYontemleri (YontemAdi, Aciklama)
                SELECT 'Diğer', 'Başka bir yol ile ödeme'
                WHERE NOT EXISTS (SELECT 1 FROM OdemeYontemleri WHERE YontemAdi='Diğer');

                -- Gider kategorileri
                INSERT INTO Kategoriler (KategoriAdi, KategoriTuru)
                SELECT 'Kira', 'Gider'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE KategoriAdi='Kira');

                INSERT INTO Kategoriler (KategoriAdi, KategoriTuru)
                SELECT 'Market', 'Gider'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE KategoriAdi='Market');

                INSERT INTO Kategoriler (KategoriAdi, KategoriTuru)
                SELECT 'Fatura', 'Gider'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE KategoriAdi='Fatura');

                INSERT INTO Kategoriler (KategoriAdi, KategoriTuru)
                SELECT 'Ulaşım', 'Gider'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE KategoriAdi='Ulaşım');

                INSERT INTO Kategoriler (KategoriAdi, KategoriTuru)
                SELECT 'Sağlık', 'Gider'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE KategoriAdi='Sağlık');

                INSERT INTO Kategoriler (KategoriAdi, KategoriTuru)
                SELECT 'Eğlence', 'Gider'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE KategoriAdi='Eğlence');

                INSERT INTO Kategoriler (KategoriAdi, KategoriTuru)
                SELECT 'Diğer', 'Gider'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE KategoriAdi='Diğer');

                -- Gelir kategorileri
                INSERT INTO Kategoriler (KategoriAdi, KategoriTuru)
                SELECT 'Maaş', 'Gelir'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE KategoriAdi='Maaş');

                INSERT INTO Kategoriler (KategoriAdi, KategoriTuru)
                SELECT 'Prim', 'Gelir'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE KategoriAdi='Prim');

                INSERT INTO Kategoriler (KategoriAdi, KategoriTuru)
                SELECT 'Ek Gelir', 'Gelir'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE KategoriAdi='Ek Gelir');

                INSERT INTO Kategoriler (KategoriAdi, KategoriTuru)
                SELECT 'Hediye', 'Gelir'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE KategoriAdi='Hediye');

                INSERT INTO Kategoriler (KategoriAdi, KategoriTuru)
                SELECT 'Yatırım Geliri', 'Gelir'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE KategoriAdi='Yatırım Geliri');

                ";

                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.ExecuteNonQuery();
                }

                baglanti.Close();
            }
        }
    }
}