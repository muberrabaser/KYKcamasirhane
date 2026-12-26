using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using KYKcamasirhane.Models;
using KYKcamasirhane.Properties;

namespace KYKcamasirhane.Repositories
{
    public class OgrenciRepositories
    {
        public List<Ogrenci> TumunuGetir()
        {
            List<Ogrenci> liste = new List<Ogrenci>();
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "SELECT Id, AdSoyad, OdaNo, Telefon FROM ogrenciler ORDER BY Id ASC";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(new Ogrenci
                        {
                            Id = okuyucu.GetInt32("Id"),
                            AdSoyad = okuyucu["AdSoyad"] == DBNull.Value ? "" : okuyucu["AdSoyad"].ToString(),
                            OdaNo = okuyucu["OdaNo"] == DBNull.Value ? "" : okuyucu["OdaNo"].ToString(),
                            Telefon = okuyucu["Telefon"] == DBNull.Value ? "" : okuyucu["Telefon"].ToString()
                        });
                    }
                }
            }
            return liste;
        }

        public void Ekle(Ogrenci ogrenci)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO ogrenciler(AdSoyad, OdaNo, Telefon) VALUES (@ad, @oda, @telefon)";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", ogrenci.AdSoyad);
                    komut.Parameters.AddWithValue("@oda", string.IsNullOrWhiteSpace(ogrenci.OdaNo) ? "-" : ogrenci.OdaNo.Trim());
                    komut.Parameters.AddWithValue("@telefon", string.IsNullOrWhiteSpace(ogrenci.Telefon) ? (object)DBNull.Value : ogrenci.Telefon.Trim());
                    komut.ExecuteNonQuery();
                }
            }
        }

        public int EkleVeIdGetir(Ogrenci ogrenci)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO ogrenciler(AdSoyad, OdaNo, Telefon) VALUES (@ad, @oda, @telefon); SELECT LAST_INSERT_ID();";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", ogrenci.AdSoyad);
                    komut.Parameters.AddWithValue("@oda", string.IsNullOrWhiteSpace(ogrenci.OdaNo) ? "-" : ogrenci.OdaNo.Trim());
                    komut.Parameters.AddWithValue("@telefon", string.IsNullOrWhiteSpace(ogrenci.Telefon) ? (object)DBNull.Value : ogrenci.Telefon.Trim());
                    return Convert.ToInt32(komut.ExecuteScalar());
                }
            }
        }

        public void Guncelle(Ogrenci ogrenci)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "UPDATE ogrenciler SET AdSoyad=@ad, OdaNo=@oda, Telefon=@telefon WHERE Id=@id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", ogrenci.AdSoyad);
                    komut.Parameters.AddWithValue("@oda", string.IsNullOrWhiteSpace(ogrenci.OdaNo) ? "-" : ogrenci.OdaNo.Trim());
                    komut.Parameters.AddWithValue("@telefon", string.IsNullOrWhiteSpace(ogrenci.Telefon) ? (object)DBNull.Value : ogrenci.Telefon.Trim());
                    komut.Parameters.AddWithValue("@id", ogrenci.Id);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void Sil(int id)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "DELETE FROM ogrenciler WHERE Id=@id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", id);
                    komut.ExecuteNonQuery();
                }
            }
        }
    }
}
