using KYKcamasirhane.Models;
using KYKcamasirhane.Properties;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace KYKcamasirhane.Repositories
{
    public class ProgramRepository
    {
        public List<ProgramTuru> TumunuGetir()
        {
            var programlar = new List<ProgramTuru>();

            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM Programlar";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        programlar.Add(new ProgramTuru
                        {
                            Id = Convert.ToInt32(okuyucu["Id"]),
                            ProgramAdi = okuyucu["ProgramAdi"].ToString()
                        });
                    }
                }
            }

            return programlar;
        }
    }
}
