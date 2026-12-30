-- phpMyAdmin SQL Dump
-- Veritabanı: `kyk_camasirhane_db`

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

-- --------------------------------------------------------
-- Tablo için tablo yapısı `makineler`
-- Tek tabloda tüm makineler tutulur: Tur = 'Yıkama' veya 'Kurutma'
-- ProgramIdleri: desteklenen program ID'leri virgülle ayrılmış (örn: '1,2,3')
-- --------------------------------------------------------

CREATE TABLE IF NOT EXISTS `makineler` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `MakineAdi` varchar(50) COLLATE utf8mb4_turkish_ci NOT NULL,
  `Durum` varchar(20) COLLATE utf8mb4_turkish_ci NOT NULL,
  `Tur` varchar(20) COLLATE utf8mb4_turkish_ci NOT NULL DEFAULT 'Yıkama',
  `ProgramIdleri` varchar(255) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- --------------------------------------------------------
-- Tablo için tablo yapısı `ogrenciler`
-- --------------------------------------------------------

CREATE TABLE IF NOT EXISTS `ogrenciler` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `AdSoyad` varchar(100) COLLATE utf8mb4_turkish_ci NOT NULL,
  `OdaNo` varchar(20) COLLATE utf8mb4_turkish_ci NOT NULL,
  `Telefon` varchar(20) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- --------------------------------------------------------
-- Tablo için tablo yapısı `programlar`
-- Tur = 'Yıkama' veya 'Kurutma'
-- --------------------------------------------------------

CREATE TABLE IF NOT EXISTS `programlar` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `ProgramAdi` varchar(50) COLLATE utf8mb4_turkish_ci NOT NULL,
  `SureDakika` int NOT NULL DEFAULT 90,
  `Tur` varchar(20) COLLATE utf8mb4_turkish_ci NOT NULL DEFAULT 'Yıkama',
  PRIMARY KEY (`Id`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- --------------------------------------------------------
-- Tablo için tablo yapısı `randevular`
-- --------------------------------------------------------

CREATE TABLE IF NOT EXISTS `randevular` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `OgrenciId` int NOT NULL,
  `MakineId` int NOT NULL,
  `ProgramId` int NOT NULL DEFAULT 1,
  `BaslangicSaati` datetime NOT NULL,
  `BitisSaati` datetime NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `OgrenciId` (`OgrenciId`),
  KEY `MakineId` (`MakineId`),
  KEY `ProgramId` (`ProgramId`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- --------------------------------------------------------
-- Mevcut veritabanı için migrasyon sorguları (referans):
-- ALTER TABLE makineler MODIFY COLUMN Tur VARCHAR(20) NOT NULL DEFAULT 'Yıkama';
-- UPDATE makineler SET Tur = 'Yıkama' WHERE Tur = 'Camasir';
-- ALTER TABLE makineler ADD COLUMN ProgramIdleri VARCHAR(255) NULL AFTER Tur;
-- ALTER TABLE programlar MODIFY COLUMN Tur VARCHAR(20) NOT NULL DEFAULT 'Yıkama';
-- UPDATE programlar SET Tur = 'Yıkama' WHERE Tur = 'Camasir';
-- --------------------------------------------------------

COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
