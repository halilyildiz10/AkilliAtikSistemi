-- =============================================
-- DÜZELTME: RotaDetay + Eksik Konteynerler
-- =============================================
USE AtikToplamaDB;
GO
SET NOCOUNT ON;

-- Mevcut hatalı verileri temizle
DELETE FROM RotaDetay;
DELETE FROM Rotalar;
DELETE FROM Konteynerler;
GO

-- Identity sıfırla
DBCC CHECKIDENT ('Konteynerler', RESEED, 0);
DBCC CHECKIDENT ('Rotalar', RESEED, 0);
DBCC CHECKIDENT ('RotaDetay', RESEED, 0);
GO

-- ==========================================
-- KONTEYNERLER - 200 Kayıt (Düzeltilmiş)
-- ==========================================
DECLARE @i INT = 1;
WHILE @i <= 200
BEGIN
    DECLARE @bolgeId INT = ((@i - 1) % 40) + 1;
    DECLARE @kapasite DECIMAL(5,2) = CASE (@i % 5)
        WHEN 0 THEN 660.00 WHEN 1 THEN 770.00 WHEN 2 THEN 1100.00 WHEN 3 THEN 2200.00 ELSE 3300.00 END;
    DECLARE @doluluk INT = ABS(CHECKSUM(NEWID())) % 101; -- 0-100 arası
    DECLARE @kx VARCHAR(50) = CAST(ROUND(39.0 + (CAST(ABS(CHECKSUM(NEWID())) % 2500 AS FLOAT)/1000.0), 4) AS VARCHAR(50));
    DECLARE @ky VARCHAR(50) = CAST(ROUND(28.0 + (CAST(ABS(CHECKSUM(NEWID())) % 5000 AS FLOAT)/1000.0), 4) AS VARCHAR(50));
    DECLARE @bosaltma DATETIME = CASE WHEN @i % 3 = 0 THEN DATEADD(HOUR, -(ABS(CHECKSUM(NEWID())) % 168), GETDATE()) ELSE NULL END;

    INSERT INTO Konteynerler (BolgeID, Kapasite, DolulukOrani, KordinatX, KordinatY, SonBosaltilmaTarihi)
    VALUES (@bolgeId, @kapasite, @doluluk, @kx, @ky, @bosaltma);

    SET @i = @i + 1;
END
GO

-- ==========================================
-- ROTALAR - 100 Kayıt (Düzeltilmiş)
-- ==========================================
DECLARE @r INT = 1;
WHILE @r <= 100
BEGIN
    DECLARE @aracId INT = ((@r - 1) % 50) + 1;
    DECLARE @personelId INT = ((@r - 1) % 40) + 1; -- ilk 40 şoför
    DECLARE @tarih DATE = DATEADD(DAY, -(@r - 1), '2026-03-24');
    DECLARE @durum VARCHAR(20) = CASE WHEN @r <= 15 THEN N'Planlandı' ELSE N'Tamamlandı' END;

    INSERT INTO Rotalar (AracID, PersonelID, Tarih, Durum)
    VALUES (@aracId, @personelId, @tarih, @durum);

    SET @r = @r + 1;
END
GO

-- ==========================================
-- ROTA DETAY - 100 Kayıt (Düzeltilmiş)
-- ==========================================
DECLARE @d INT = 1;
DECLARE @rotaNo INT = 1;
DECLARE @sira INT = 1;

WHILE @d <= 100
BEGIN
    DECLARE @kontId INT = ((@d - 1) % 200) + 1; -- 1-200 arası konteyner

    INSERT INTO RotaDetay (RotaID, KonteynerID, ToplamaSirasi, ToplandiMi)
    VALUES (
        @rotaNo,
        @kontId,
        @sira,
        CASE WHEN @rotaNo > 15 THEN 1 ELSE 0 END
    );

    SET @sira = @sira + 1;
    IF @sira > 5
    BEGIN
        SET @sira = 1;
        SET @rotaNo = @rotaNo + 1;
    END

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

DECLARE @toplam INT;
SELECT @toplam = (SELECT COUNT(*) FROM Bolgeler) + (SELECT COUNT(*) FROM Konteynerler) + (SELECT COUNT(*) FROM Araclar) + (SELECT COUNT(*) FROM Personeller) + (SELECT COUNT(*) FROM Rotalar) + (SELECT COUNT(*) FROM RotaDetay);
PRINT '=== TOPLAM KAYIT: ' + CAST(@toplam AS VARCHAR) + ' ===';
GO
