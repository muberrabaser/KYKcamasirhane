using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using KYKcamasirhane.Models;
using KYKcamasirhane.Properties;

namespace KYKcamasirhane.Repositories
{
    public class MakineRepository
    {
        public const int BoslukDakika = 5;

        public List<Makine> TumunuGetir()
        {
            List<Makine> makineler = new List<Makine>();
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "SELECT Id, MakineAdi, Durum, Tur, ProgramIdleri FROM makineler ORDER BY Id ASC";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        makineler.Add(SatirdanOku(okuyucu));
                    }
                }
            }
            return makineler;
        }

        public List<Makine> TureGoreGetir(string tur)
        {
            List<Makine> makineler = new List<Makine>();
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "SELECT Id, MakineAdi, Durum, Tur, ProgramIdleri FROM makineler WHERE Tur = @tur ORDER BY Id ASC";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@tur", string.IsNullOrWhiteSpace(tur) ? "Yıkama" : tur);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            makineler.Add(SatirdanOku(okuyucu));
                        }
                    }
                }
            }
            return makineler;
        }

        public Makine IdIleGetir(int id)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "SELECT Id, MakineAdi, Durum, Tur, ProgramIdleri FROM makineler WHERE Id = @id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", id);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            return SatirdanOku(okuyucu);
                        }
                    }
                }
            }
            return null;
        }

        public bool MakineDoluMu(int makineId, DateTime baslangic, DateTime bitis, int haricRandevuId = 0)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = @"
                    SELECT COUNT(*) FROM randevular
                    WHERE MakineId = @makineId
                    AND (@haricId = 0 OR Id <> @haricId)
                    AND (@baslangic < DATE_ADD(BitisSaati, INTERVAL @bosluk MINUTE)
                         AND @bitis > DATE_SUB(BaslangicSaati, INTERVAL @bosluk MINUTE))";

                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@makineId", makineId);
                    komut.Parameters.AddWithValue("@haricId", haricRandevuId);
                    komut.Parameters.AddWithValue("@baslangic", baslangic);
                    komut.Parameters.AddWithValue("@bitis", bitis);
                    komut.Parameters.AddWithValue("@bosluk", BoslukDakika);

                    int sayi = Convert.ToInt32(komut.ExecuteScalar());
                    return sayi > 0;
                }
            }
        }

        public DateTime SonrakiMusaitSaatiGetir(int makineId, DateTime referansZaman)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = @"
                    SELECT MAX(BitisSaati) FROM randevular
                    WHERE MakineId = @makineId
                    AND DATE_ADD(BitisSaati, INTERVAL @bosluk MINUTE) > @referansZaman";

                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@makineId", makineId);
                    komut.Parameters.AddWithValue("@bosluk", BoslukDakika);
                    komut.Parameters.AddWithValue("@referansZaman", referansZaman);

                    object sonuc = komut.ExecuteScalar();
                    if (sonuc == null || sonuc == DBNull.Value)
                        return referansZaman;

                    DateTime enSonBitis = Convert.ToDateTime(sonuc);
                    DateTime musait = enSonBitis.AddMinutes(BoslukDakika);
                    return musait > referansZaman ? musait : referansZaman;
                }
            }
        }

        public void Ekle(Makine makine)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO makineler(MakineAdi, Durum, Tur, ProgramIdleri) VALUES(@ad, @durum, @tur, @programIdleri)";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", makine.MakineAdi);
                    komut.Parameters.AddWithValue("@durum", makine.Durum);
                    komut.Parameters.AddWithValue("@tur", string.IsNullOrWhiteSpace(makine.Tur) ? "Yıkama" : makine.Tur);
                    komut.Parameters.AddWithValue("@programIdleri", string.IsNullOrWhiteSpace(makine.ProgramIdleri) ? (object)DBNull.Value : makine.ProgramIdleri);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void Guncelle(Makine makine)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "UPDATE makineler SET MakineAdi=@ad, Durum=@durum, Tur=@tur, ProgramIdleri=@programIdleri WHERE Id=@id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", makine.MakineAdi);
                    komut.Parameters.AddWithValue("@durum", makine.Durum);
                    komut.Parameters.AddWithValue("@tur", string.IsNullOrWhiteSpace(makine.Tur) ? "Yıkama" : makine.Tur);
                    komut.Parameters.AddWithValue("@programIdleri", string.IsNullOrWhiteSpace(makine.ProgramIdleri) ? (object)DBNull.Value : makine.ProgramIdleri);
                    komut.Parameters.AddWithValue("@id", makine.Id);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void Sil(int id)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "DELETE FROM makineler WHERE Id=@id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", id);
                    komut.ExecuteNonQuery();
                }
            }
        }

        private static Makine SatirdanOku(MySqlDataReader okuyucu)
        {
            return new Makine
            {
                Id = Convert.ToInt32(okuyucu["Id"]),
                MakineAdi = okuyucu["MakineAdi"].ToString(),
                Durum = okuyucu["Durum"].ToString(),
                Tur = okuyucu["Tur"] == DBNull.Value || string.IsNullOrWhiteSpace(okuyucu["Tur"].ToString())
                    ? "Yıkama"
                    : okuyucu["Tur"].ToString(),
                ProgramIdleri = okuyucu["ProgramIdleri"] == DBNull.Value
                    ? string.Empty
                    : okuyucu["ProgramIdleri"].ToString()
            };
        }
    }
}
