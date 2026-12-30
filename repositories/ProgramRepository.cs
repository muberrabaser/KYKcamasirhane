using KYKcamasirhane.Models;
using KYKcamasirhane.Properties;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;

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
                string sorgu = "SELECT Id, ProgramAdi, SureDakika, Tur FROM programlar ORDER BY Id ASC";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        programlar.Add(SatirdanOku(okuyucu));
                    }
                }
            }

            return programlar;
        }

        public List<ProgramTuru> TureGoreGetir(string tur)
        {
            var programlar = new List<ProgramTuru>();

            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "SELECT Id, ProgramAdi, SureDakika, Tur FROM programlar WHERE Tur = @tur ORDER BY Id ASC";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@tur", string.IsNullOrWhiteSpace(tur) ? "Yıkama" : tur);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            programlar.Add(SatirdanOku(okuyucu));
                        }
                    }
                }
            }

            return programlar;
        }

        public List<ProgramTuru> IdlereGoreGetir(IEnumerable<int> programIdleri)
        {
            var idListesi = programIdleri?.Where(id => id > 0).Distinct().ToList() ?? new List<int>();
            var programlar = new List<ProgramTuru>();
            if (idListesi.Count == 0)
                return programlar;

            var paramAdlari = idListesi.Select((_, i) => "@p" + i).ToList();
            string sorgu = $"SELECT Id, ProgramAdi, SureDakika, Tur FROM programlar WHERE Id IN ({string.Join(",", paramAdlari)}) ORDER BY Id ASC";

            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    for (int i = 0; i < idListesi.Count; i++)
                    {
                        komut.Parameters.AddWithValue(paramAdlari[i], idListesi[i]);
                    }
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            programlar.Add(SatirdanOku(okuyucu));
                        }
                    }
                }
            }

            return programlar;
        }

        public ProgramTuru IdIleGetir(int id)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "SELECT Id, ProgramAdi, SureDakika, Tur FROM programlar WHERE Id=@id";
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

        public void Ekle(ProgramTuru program)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO programlar (ProgramAdi, SureDakika, Tur) VALUES (@ad, @sure, @tur)";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", program.ProgramAdi);
                    komut.Parameters.AddWithValue("@sure", program.SureDakika);
                    komut.Parameters.AddWithValue("@tur", string.IsNullOrWhiteSpace(program.Tur) ? "Yıkama" : program.Tur);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void Guncelle(ProgramTuru program)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "UPDATE programlar SET ProgramAdi=@ad, SureDakika=@sure, Tur=@tur WHERE Id=@id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", program.ProgramAdi);
                    komut.Parameters.AddWithValue("@sure", program.SureDakika);
                    komut.Parameters.AddWithValue("@tur", string.IsNullOrWhiteSpace(program.Tur) ? "Yıkama" : program.Tur);
                    komut.Parameters.AddWithValue("@id", program.Id);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void Sil(int id)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "DELETE FROM programlar WHERE Id=@id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", id);
                    komut.ExecuteNonQuery();
                }
            }
        }

        private static ProgramTuru SatirdanOku(MySqlDataReader okuyucu)
        {
            return new ProgramTuru
            {
                Id = Convert.ToInt32(okuyucu["Id"]),
                ProgramAdi = okuyucu["ProgramAdi"].ToString(),
                SureDakika = okuyucu["SureDakika"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(okuyucu["SureDakika"]),
                Tur = okuyucu["Tur"] == DBNull.Value || string.IsNullOrWhiteSpace(okuyucu["Tur"].ToString())
                    ? "Yıkama"
                    : okuyucu["Tur"].ToString()
            };
        }
    }
}
