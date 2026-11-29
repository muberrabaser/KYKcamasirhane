using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using KYKcamasirhane.Models;
using Kykcamasirhane.Models;
using KYKcamasirhane.Properties;
using System.Security.Cryptography.X509Certificates;

namespace KYKcamasirhane.Repositories
{
    public class RandevuRepository
    {
        public List<Randevu> TumunuGetir()
        {
            List<Randevu> randevular = new List<Randevu>();
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = @"SELECT r.Id, r.Ogrenci.ID, r.MakineId, r.TarihSaat,
                          o. AdSoyad AS OgrenciAd, m.MakineAdi AS MakineAd 
                            FROM Randevular r
                            INNER JOIN Ogrenciler o ON r.OgrenciId=o.Id
                            INNER JOIN Makineler m ON r.MakineId= m.Id
                            ORDER BY r.TarihSaat DESC";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        randevular.Add(new Randevu
                        {
                            Id = Convert.ToInt32(okuyucu["Id"]),
                            OgrenciId = Convert.ToInt32(okuyucu["OgrenciId"]),
                            MakineId = Convert.ToInt32(okuyucu["MakineId"]),
                            Tarihsaat = Convert.ToDateTime(okuyucu["TarihSaat"]),
                            OgrenciAdSoyad = okuyucu["OgrenciAd"].ToString(),
                            MakineAdi = okuyucu["MakineAd"].ToString()
                        });
                    }
                }

            }
            return randevular;
        }

        public void Ekle(Randevu randevu)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Randevular(OgrenciId, MakineId) VALUES(@ogrenciId,@MakineId, @tarihSaat)";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ogrenciId", randevu.OgrenciId);
                    komut.Parameters.AddWithValue("@makineId", randevu.MakineId);
                    komut.Parameters.AddWithValue("@tarihSaat", randevu.Tarihsaat);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void Sil(int id)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "DELETE FROM Randevular WHERE Id=@id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", id);
                    komut.ExecuteNonQuery();
                }
            }

        }
        public bool MakineDoluMu(int makineId, DateTime tarihSaat)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "SELECT COUNT(*) FROM Randevular WHERE MakineId=@makineId AND TarihSaat=@tarihSaat";
                using(var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@makineId", makineId);
                    komut.Parameters.AddWithValue("@tarihSaat", tarihSaat);
                    int kayitsayisi = Convert.ToInt32(komut.ExecuteScalar());
                    return kayitsayisi> 0;
                }
            }
        }
    }
}