using KYKcamasirhane.Models;
using KYKcamasirhane.Properties;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace KYKcamasirhane.Repositories
{
    public class RandevuRepository
    {
        public List<Randevu> TumunuGetir()
        {
            List<Randevu> liste = new List<Randevu>();
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = @"
                    SELECT r.Id, r.OgrenciId, r.MakineId, r.ProgramId, r.BaslangicSaati, r.BitisSaati,
                           o.AdSoyad AS OgrenciAdSoyad, m.MakineAdi, p.ProgramAdi
                    FROM randevular r
                    INNER JOIN ogrenciler o ON r.OgrenciId = o.Id
                    INNER JOIN makineler m ON r.MakineId = m.Id
                    INNER JOIN programlar p ON r.ProgramId = p.Id
                    ORDER BY r.BaslangicSaati DESC";

                using (var komut = new MySqlCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(new Randevu
                        {
                            Id = okuyucu.GetInt32("Id"),
                            OgrenciId = okuyucu.GetInt32("OgrenciId"),
                            MakineId = okuyucu.GetInt32("MakineId"),
                            ProgramId = okuyucu.GetInt32("ProgramId"),
                            BaslangicSaati = okuyucu.GetDateTime("BaslangicSaati"),
                            BitisSaati = okuyucu.GetDateTime("BitisSaati"),
                            OgrenciAdSoyad = okuyucu.GetString("OgrenciAdSoyad"),
                            MakineAdi = okuyucu.GetString("MakineAdi"),
                            ProgramAdi = okuyucu.GetString("ProgramAdi")
                        });
                    }
                }
            }
            return liste;
        }

        public int AylikRandevuSayisiGetir(int ogrenciId, int yil, int ay)
        {
            return AylikRandevuSayisiGetir(ogrenciId, yil, ay, 0);
        }

        public int AylikRandevuSayisiGetir(int ogrenciId, int yil, int ay, int haricRandevuId)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = @"
                    SELECT COUNT(*) FROM randevular
                    WHERE OgrenciId = @ogrenciId
                    AND YEAR(BaslangicSaati) = @yil
                    AND MONTH(BaslangicSaati) = @ay
                    AND (@haricId = 0 OR Id <> @haricId)";

                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ogrenciId", ogrenciId);
                    komut.Parameters.AddWithValue("@yil", yil);
                    komut.Parameters.AddWithValue("@ay", ay);
                    komut.Parameters.AddWithValue("@haricId", haricRandevuId);
                    return Convert.ToInt32(komut.ExecuteScalar());
                }
            }
        }

        public void Ekle(Randevu randevu)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = @"
                    INSERT INTO randevular (OgrenciId, MakineId, ProgramId, BaslangicSaati, BitisSaati)
                    VALUES (@ogrenciId, @makineId, @programId, @baslangic, @bitis)";

                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ogrenciId", randevu.OgrenciId);
                    komut.Parameters.AddWithValue("@makineId", randevu.MakineId);
                    komut.Parameters.AddWithValue("@programId", randevu.ProgramId);
                    komut.Parameters.AddWithValue("@baslangic", randevu.BaslangicSaati);
                    komut.Parameters.AddWithValue("@bitis", randevu.BitisSaati);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void Guncelle(Randevu randevu)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = @"
                    UPDATE randevular
                    SET OgrenciId = @ogrenciId,
                        MakineId = @makineId,
                        ProgramId = @programId,
                        BaslangicSaati = @baslangic,
                        BitisSaati = @bitis
                    WHERE Id = @id";

                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ogrenciId", randevu.OgrenciId);
                    komut.Parameters.AddWithValue("@makineId", randevu.MakineId);
                    komut.Parameters.AddWithValue("@programId", randevu.ProgramId);
                    komut.Parameters.AddWithValue("@baslangic", randevu.BaslangicSaati);
                    komut.Parameters.AddWithValue("@bitis", randevu.BitisSaati);
                    komut.Parameters.AddWithValue("@id", randevu.Id);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void Sil(int id)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "DELETE FROM randevular WHERE Id=@id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", id);
                    komut.ExecuteNonQuery();
                }
            }
        }
    }
}
