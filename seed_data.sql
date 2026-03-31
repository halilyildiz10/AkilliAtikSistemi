-- =============================================
-- Akıllı Atık Yönetim Sistemi - 500 Benzersiz Kayıt
-- Türkçe Karakter (UTF-8) Garantili Sürüm
-- =============================================
USE AtikToplamaDB;
GO

SET NOCOUNT ON;

-- Mevcut verileri temizle
DELETE FROM RotaDetay;
DELETE FROM Rotalar;
DELETE FROM Konteynerler;
DELETE FROM Araclar;
DELETE FROM Personeller;
DELETE FROM Bolgeler;
GO

-- Identity sıfırla
DBCC CHECKIDENT ('Bolgeler', RESEED, 0);
DBCC CHECKIDENT ('Konteynerler', RESEED, 0);
DBCC CHECKIDENT ('Araclar', RESEED, 0);
DBCC CHECKIDENT ('Personeller', RESEED, 0);
DBCC CHECKIDENT ('Rotalar', RESEED, 0);
DBCC CHECKIDENT ('RotaDetay', RESEED, 0);
GO

-- ==========================================
-- 1) BÖLGELER - 40 Benzersiz Mahalle
-- ==========================================
INSERT INTO Bolgeler (BolgeAdi, PostaKodu) VALUES
(N'Çankaya Mahallesi', '06690'),
(N'Keçiören Merkez', '06280'),
(N'Yenimahalle Batıkent', '06370'),
(N'Etimesgut Eryaman', '06790'),
(N'Mamak Şahintepe', '06620'),
(N'Sincan Fatih', '06930'),
(N'Altındağ Hamamönü', '06040'),
(N'Pursaklar Saray', '06145'),
(N'Gölbaşı İncek', '06830'),
(N'Polatlı Merkez', '06900'),
(N'Kadıköy Moda', '34710'),
(N'Beşiktaş Levent', '34340'),
(N'Üsküdar Çengelköy', '34680'),
(N'Bakırköy Ataköy', '34158'),
(N'Beyoğlu Cihangir', '34433'),
(N'Şişli Mecidiyeköy', '34387'),
(N'Fatih Sultanahmet', '34122'),
(N'Ataşehir İçerenköy', '34752'),
(N'Pendik Kurtköy', '34912'),
(N'Maltepe Cevizli', '34846'),
(N'Bornova Evka', '35040'),
(N'Karşıyaka Bostanlı', '35540'),
(N'Konak Alsancak', '35220'),
(N'Buca Tınaztepe', '35390'),
(N'Bayraklı Manavkuyu', '35530'),
(N'Nilüfer Beşevler', '16110'),
(N'Osmangazi Heykel', '16040'),
(N'Yıldırım Esenevler', '16350'),
(N'Seyhan Çukurova', '01120'),
(N'Yüreğir Kışla', '01230'),
(N'Muratpaşa Lara', '07100'),
(N'Konyaaltı Hurma', '07070'),
(N'Kepez Varsak', '07060'),
(N'Selçuklu Bosna', '42060'),
(N'Meram Havzan', '42040'),
(N'Odunpazarı Batıkent', '26140'),
(N'Tepebaşı Emek', '26170'),
(N'Serdivan Arabacıalanı', '54050'),
(N'Atakum Atakent', '55200'),
(N'Canik Yalı', '55060');
GO

-- ==========================================
-- 2) ARAÇLAR - 50 Araç
-- ==========================================
INSERT INTO Araclar (Plaka, TasimaKapasitesi, AktifMi) VALUES
('06 ATK 001', 8000, 1), ('06 ATK 002', 10000, 1), ('06 ATK 003', 6000, 1),
('06 ATK 004', 12000, 1), ('06 ATK 005', 8500, 1), ('06 ATK 006', 7000, 1),
('06 ATK 007', 9000, 1), ('06 ATK 008', 11000, 1), ('06 ATK 009', 6500, 0),
('06 ATK 010', 8000, 1), ('34 ATK 011', 10000, 1), ('34 ATK 012', 12000, 1),
('34 ATK 013', 9500, 1), ('34 ATK 014', 7500, 1), ('34 ATK 015', 8000, 0),
('34 ATK 016', 11000, 1), ('34 ATK 017', 6000, 1), ('34 ATK 018', 9000, 1),
('34 ATK 019', 10500, 1), ('34 ATK 020', 7000, 1), ('35 ATK 021', 8500, 1),
('35 ATK 022', 9000, 1), ('35 ATK 023', 7000, 0), ('35 ATK 024', 10000, 1),
('35 ATK 025', 6500, 1), ('16 ATK 026', 8000, 1), ('16 ATK 027', 11000, 1),
('16 ATK 028', 9500, 1), ('01 ATK 029', 7500, 1), ('01 ATK 030', 10000, 1),
('07 ATK 031', 8000, 1), ('07 ATK 032', 9000, 0), ('07 ATK 033', 12000, 1),
('42 ATK 034', 7000, 1), ('42 ATK 035', 8500, 1), ('26 ATK 036', 10000, 1),
('26 ATK 037', 6000, 1), ('54 ATK 038', 9000, 1), ('55 ATK 039', 7500, 1),
('55 ATK 040', 8000, 1), ('06 ÇÖP 041', 11000, 1), ('06 ÇÖP 042', 9500, 0),
('34 ÇÖP 043', 8000, 1), ('34 ÇÖP 044', 10000, 1), ('35 ÇÖP 045', 7000, 1),
('16 ÇÖP 046', 12000, 1), ('07 ÇÖP 047', 6500, 1), ('42 ÇÖP 048', 9000, 1),
('01 ÇÖP 049', 8500, 1), ('06 ÇÖP 050', 10000, 1);
GO

-- ==========================================
-- 3) PERSONELLER - 60 Kişi
-- ==========================================
INSERT INTO Personeller (Ad, Soyad, Telefon, Rol) VALUES
(N'Ahmet', N'Yılmaz', '05321001001', N'Şoför'),
(N'Mehmet', N'Kaya', '05321001002', N'Şoför'),
(N'Mustafa', N'Demir', '05321001003', N'Şoför'),
(N'Ali', N'Çelik', '05321001004', N'Şoför'),
(N'Hüseyin', N'Şahin', '05321001005', N'Şoför'),
(N'Hasan', N'Yıldız', '05321001006', N'Şoför'),
(N'İbrahim', N'Öztürk', '05321001007', N'Şoför'),
(N'Osman', N'Aydın', '05321001008', N'Şoför'),
(N'Murat', N'Özdemir', '05321001009', N'Şoför'),
(N'Emre', N'Arslan', '05321001010', N'Şoför'),
(N'Burak', N'Doğan', '05321001011', N'Şoför'),
(N'Serkan', N'Kılıç', '05321001012', N'Şoför'),
(N'Fatih', N'Aslan', '05321001013', N'Şoför'),
(N'Kadir', N'Çetin', '05321001014', N'Şoför'),
(N'Yusuf', N'Koç', '05321001015', N'Şoför'),
(N'Onur', N'Kurt', '05321001016', N'Şoför'),
(N'Cem', N'Erdoğan', '05321001017', N'Şoför'),
(N'Barış', N'Başaran', '05321001018', N'Şoför'),
(N'Tolga', N'Aksoy', '05321001019', N'Şoför'),
(N'Kerem', N'Polat', '05321001020', N'Şoför'),
(N'Eren', N'Özkan', '05321001021', N'Şoför'),
(N'Tuncay', N'Güneş', '05321001022', N'Şoför'),
(N'Selim', N'Korkmaz', '05321001023', N'Şoför'),
(N'Deniz', N'Çelik', '05321001024', N'Şoför'),
(N'Volkan', N'Ünal', '05321001025', N'Şoför'),
(N'Caner', N'Yalçın', '05321001026', N'Şoför'),
(N'Baran', N'Güler', '05321001027', N'Şoför'),
(N'Erdem', N'Tekin', '05321001028', N'Şoför'),
(N'Alp', N'Sarı', '05321001029', N'Şoför'),
(N'Kaan', N'Kaplan', '05321001030', N'Şoför'),
(N'Uğur', N'Taş', '05321001031', N'Şoför'),
(N'Sinan', N'Aktaş', '05321001032', N'Şoför'),
(N'Berk', N'Bulut', '05321001033', N'Şoför'),
(N'Arda', N'Acar', '05321001034', N'Şoför'),
(N'Can', N'Yüksel', '05321001035', N'Şoför'),
(N'Halil', N'Ateş', '05321001036', N'Yönetici'),
(N'Ömer', N'Avci', '05321001037', N'Yönetici'),
(N'Fikret', N'Türk', '05321001038', N'Yönetici'),
(N'Necati', N'Bozkurt', '05321001039', N'Yönetici'),
(N'Taner', N'Işık', '05321001040', N'Yönetici'),
(N'Oğuz', N'Bal', '05321001041', N'Teknisyen'),
(N'Levent', N'Duran', '05321001042', N'Teknisyen'),
(N'Ferhat', N'Kara', '05321001043', N'Teknisyen'),
(N'Gökhan', N'Tunç', '05321001044', N'Teknisyen'),
(N'Zafer', N'Ceylan', '05321001045', N'Teknisyen'),
(N'Tarık', N'Eren', '05321001046', N'Teknisyen'),
(N'Harun', N'Koçak', '05321001047', N'Teknisyen'),
(N'Engin', N'Peker', '05321001048', N'Teknisyen'),
(N'Taylan', N'Sönmez', '05321001049', N'Teknisyen'),
(N'Umut', N'Gündüz', '05321001050', N'Teknisyen'),
(N'Serhat', N'Bayrak', '05321001051', N'Şoför'),
(N'Orhan', N'Karaca', '05321001052', N'Şoför'),
(N'Tugay', N'Duman', '05321001053', N'Şoför'),
(N'Batuhan', N'Şen', '05321001054', N'Şoför'),
(N'Adem', N'Kılınç', '05321001055', N'Şoför'),
(N'Bilal', N'Taşkın', '05321001056', N'Şoför'),
(N'Cihan', N'Çakmak', '05321001057', N'Şoför'),
(N'Doğukan', N'Elmas', '05321001058', N'Şoför'),
(N'Erhan', N'Güngör', '05321001059', N'Şoför'),
(N'Furkan', N'Genç', '05321001060', N'Şoför');
GO

-- ==========================================
-- 4) KONTEYNERLER - 200 Adet
-- ==========================================
DECLARE @i INT = 1;
WHILE @i <= 200
BEGIN
    INSERT INTO Konteynerler (BolgeID, Kapasite, DolulukOrani, KordinatX, KordinatY, SonBosaltilmaTarihi)
    VALUES (
        ((@i - 1) % 40) + 1,
        CASE (@i % 5) WHEN 0 THEN 660.00 WHEN 1 THEN 770.00 WHEN 2 THEN 110.00 WHEN 3 THEN 220.00 ELSE 330.00 END,
        ABS(CHECKSUM(NEWID())) % 101,
        CAST(39.0 + (ABS(CHECKSUM(NEWID())) % 250) / 100.0 AS VARCHAR(50)),
        CAST(28.0 + (ABS(CHECKSUM(NEWID())) % 500) / 100.0 AS VARCHAR(50)),
        CASE WHEN @i % 3 = 0 THEN DATEADD(HOUR, -(ABS(CHECKSUM(NEWID())) % 168), GETDATE()) ELSE NULL END
    );
    SET @i = @i + 1;
END
GO

-- ==========================================
-- 5) ROTALAR - 100 Adet
-- ==========================================
DECLARE @r INT = 1;
WHILE @r <= 100
BEGIN
    INSERT INTO Rotalar (AracID, PersonelID, Tarih, Durum)
    VALUES (
        ((@r - 1) % 50) + 1,
        ((@r - 1) % 40) + 1,
        DATEADD(DAY, -(@r - 1), '2026-03-24'),
        CASE WHEN @r <= 15 THEN N'Planlandı' ELSE N'Tamamlandı' END
    );
    SET @r = @r + 1;
END
GO

-- ==========================================
-- 6) ROTA DETAY - 100 Adet
-- ==========================================
DECLARE @d INT = 1;
DECLARE @rotaNo INT = 1;
DECLARE @sira INT = 1;

WHILE @d <= 100
BEGIN
    INSERT INTO RotaDetay (RotaID, KonteynerID, ToplamaSirasi, ToplandiMi)
    VALUES (@rotaNo, ((@d - 1) % 200) + 1, @sira, CASE WHEN @rotaNo > 15 THEN 1 ELSE 0 END);
    
    SET @sira = @sira + 1;
    IF @sira > 5 BEGIN SET @sira = 1; SET @rotaNo = @rotaNo + 1; END
    SET @d = @d + 1;
END
GO

-- ÖZET
SELECT 'Bolgeler' AS Tablo, COUNT(*) AS Kayit FROM Bolgeler
UNION ALL SELECT 'Konteynerler', COUNT(*) FROM Konteynerler
UNION ALL SELECT 'Araclar', COUNT(*) FROM Araclar
UNION ALL SELECT 'Personeller', COUNT(*) FROM Personeller
UNION ALL SELECT 'Rotalar', COUNT(*) FROM Rotalar
UNION ALL SELECT 'RotaDetay', COUNT(*) FROM RotaDetay;
GO
