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
                string sorgu = "SELECT Id, MakineAdi, Durum, Tur FROM makineler ORDER BY Id ASC";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        makineler.Add(new Makine
                        {
                            Id = Convert.ToInt32(okuyucu["Id"]),
                            MakineAdi = okuyucu["MakineAdi"].ToString(),
                            Durum = okuyucu["Durum"].ToString(),
                            Tur = okuyucu["Tur"] == DBNull.Value || string.IsNullOrWhiteSpace(okuyucu["Tur"].ToString())
                                ? "Camasir"
                                : okuyucu["Tur"].ToString()
                        });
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
                string sorgu = "SELECT Id, MakineAdi, Durum, Tur FROM makineler WHERE Tur = @tur ORDER BY Id ASC";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@tur", string.IsNullOrWhiteSpace(tur) ? "Camasir" : tur);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            makineler.Add(new Makine
                            {
                                Id = Convert.ToInt32(okuyucu["Id"]),
                                MakineAdi = okuyucu["MakineAdi"].ToString(),
                                Durum = okuyucu["Durum"].ToString(),
                                Tur = okuyucu["Tur"] == DBNull.Value || string.IsNullOrWhiteSpace(okuyucu["Tur"].ToString())
                                    ? "Camasir"
                                    : okuyucu["Tur"].ToString()
                            });
                        }
                    }
                }
            }
            return makineler;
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
                string sorgu = "INSERT INTO makineler(MakineAdi, Durum, Tur) VALUES(@ad, @durum, @tur)";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", makine.MakineAdi);
                    komut.Parameters.AddWithValue("@durum", makine.Durum);
                    komut.Parameters.AddWithValue("@tur", string.IsNullOrWhiteSpace(makine.Tur) ? "Camasir" : makine.Tur);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void Guncelle(Makine makine)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "UPDATE makineler SET MakineAdi=@ad, Durum=@durum, Tur=@tur WHERE Id=@id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", makine.MakineAdi);
                    komut.Parameters.AddWithValue("@durum", makine.Durum);
                    komut.Parameters.AddWithValue("@tur", string.IsNullOrWhiteSpace(makine.Tur) ? "Camasir" : makine.Tur);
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
    }
}
