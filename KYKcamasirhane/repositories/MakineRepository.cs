using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using KYKcamasirhane.Models;
using KYKcamasirhane.Properties;


namespace KYKcamasirhane.Repositories
{
    public class MakineRepository
    {
        public List<Makine> TumunuGetir()
        {
            List<Makine> makineler = new List<Makine>();
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "SELECT Id, MakineAdi, Durum FROM Makineler";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while(okuyucu.Read())
                    {
                        makineler.Add(new Makine
                        {
                            Id = Convert.ToInt32(okuyucu["Id"]),
                            MakineAdi=okuyucu["MAkineAdi"].ToString(),
                            Durum = okuyucu["Durum"].ToString()
                        });
                    }
                }
            }
            return makineler;
        }
        public void Ekle(Makine makine)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Makineler(MakineAdi, Durum) VALUES(@ad, @durum)";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", makine.MakineAdi);
                    komut.Parameters.AddWithValue("@durum", makine.Durum);
                    komut.ExecuteNonQuery();
                }
            }
        }
        public void Guncelle(Makine makine)
        {
            using(var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "UPDATE Makineler SET MakineAdi=@ad, Durum=@durum WHERE Id=@id";
                using(var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", makine.MakineAdi);
                    komut.Parameters.AddWithValue("@durum", makine.Durum);
                    komut.Parameters.AddWithValue("@Id", makine.Id);
                    komut.ExecuteNonQuery();
                }
            }
        }
        public void Sil(int id)
        {
            using (var baglanti=DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "DELETE FROM Makineler WHERE Id=@id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("æid", id);
                    komut.ExecuteNonQuery() ;
                }
            }
        }
    }
}