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
                string sorgu = "SELECT* FROM Ogrenciler";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(new Ogrenci
                        {
                            Id = okuyucu.GetInt32("Id"),
                            AdSoyad = okuyucu.GetString("AdSoyad"),
                            OdaNo = okuyucu.GetString("OdaNo"),
                            Telefon= okuyucu.GetString("Telefon")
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
                string sorgu = "INSERT INTO Ogrenciler(AdSoyad, OdaNo, Telefon) VALUES (@ad,@oda, @telefon)";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", ogrenci.AdSoyad);
                    komut.Parameters.AddWithValue("@oda", ogrenci.OdaNo);
                    komut.Parameters.AddWithValue("@telefon", ogrenci.Telefon);
                    komut.ExecuteNonQuery();
                }
            }
        }
        public void Guncelle(Ogrenci ogrenci)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "UPDATE Ogrenciler SET AdSoyad=@ad, OdaNo=@oda WHERE Id=@id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", ogrenci.AdSoyad);
                    komut.Parameters.AddWithValue("@oda", ogrenci.OdaNo);
                    komut.Parameters.AddWithValue("@telefon", ogrenci.Telefon);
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
                string sorgu = "DELETE FROM Ogrenciler WHERE Id=@id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", id);
                    komut.ExecuteNonQuery();
                }
            }
        }
    }

}
