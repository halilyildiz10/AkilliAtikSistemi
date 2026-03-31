USE AtikToplamaDB;
GO

SET NOCOUNT ON;
PRINT N'5000 Veri Ekleniyor... Lütfen bekleyin.';

-- 1. 200 Yeni Bölge
DECLARE @i INT = 1;
WHILE @i <= 200
BEGIN
    INSERT INTO Bolgeler (BolgeAdi, PostaKodu) 
    VALUES (N'Simülasyon Bölgesi ' + CAST(@i AS NVARCHAR(10)), '06' + RIGHT('000' + CAST(@i AS VARCHAR(3)), 3));
    SET @i = @i + 1;
END
PRINT N'200 Bölge eklendi.';

-- 2. 400 Araç
SET @i = 1;
WHILE @i <= 400
BEGIN
    INSERT INTO Araclar (Plaka, TasimaKapasitesi, AktifMi)
    VALUES (N'06 SIM ' + RIGHT('000' + CAST(@i AS VARCHAR(3)), 3), ROUND(RAND()*5000 + 1000, 0), 1);
    SET @i = @i + 1;
END
PRINT N'400 Araç eklendi.';

-- 3. 400 Personel (250 Şoför, 150 Temizlikçi)
SET @i = 1;
WHILE @i <= 400
BEGIN
    DECLARE @rol NVARCHAR(50) = CASE WHEN @i <= 250 THEN N'Şoför' ELSE N'Temizlikçi' END;
    INSERT INTO Personeller (Ad, Soyad, Telefon, Rol)
    VALUES (N'Personel' + CAST(@i AS NVARCHAR(10)), N'Soyisim' + CAST(@i AS NVARCHAR(10)), N'0555000' + RIGHT('0000' + CAST(@i AS VARCHAR(4)), 4), @rol);
    SET @i = @i + 1;
END
PRINT N'400 Personel eklendi.';

-- 4. 2500 Konteyner
-- Daha hızlı çalışması için ORDER BY NEWID() yerine geçici bir tablo kullanacağız
CREATE TABLE #TempBolgeler (RowId INT IDENTITY(1,1), BolgeID INT);
INSERT INTO #TempBolgeler (BolgeID) SELECT BolgeID FROM Bolgeler;
DECLARE @TotalBolge INT = (SELECT COUNT(*) FROM #TempBolgeler);

SET @i = 1;
WHILE @i <= 2500
BEGIN
    DECLARE @RandBolgeRow INT = ROUND(RAND() * (@TotalBolge - 1), 0) + 1;
    DECLARE @RandBolgeID INT = (SELECT BolgeID FROM #TempBolgeler WHERE RowId = @RandBolgeRow);
    
    INSERT INTO Konteynerler (BolgeID, Kapasite, KordinatX, KordinatY, DolulukOrani, SonBosaltilmaTarihi)
    VALUES (
        @RandBolgeID, 
        CAST((ROUND(RAND()*5, 0) * 110 + 110) AS FLOAT),
        RAND() * 1.5 + 39.0, -- Enlem (Ankara civarı)
        RAND() * 1.5 + 32.0, -- Boylam (Ankara civarı)
        CAST(ROUND(RAND()*100, 0) AS TINYINT),
        DATEADD(day, -ROUND(RAND()*10, 0), GETDATE())
    );
    SET @i = @i + 1;
END
DROP TABLE #TempBolgeler;
PRINT N'2500 Konteyner eklendi.';

-- 5. 500 Rota ve 1000 Rota Detayı
CREATE TABLE #TempAraclar (RowId INT IDENTITY(1,1), AracID INT);
INSERT INTO #TempAraclar (AracID) SELECT AracID FROM Araclar;
DECLARE @TotalArac INT = (SELECT COUNT(*) FROM #TempAraclar);

CREATE TABLE #TempSoforler (RowId INT IDENTITY(1,1), PersonelID INT);
INSERT INTO #TempSoforler (PersonelID) SELECT PersonelID FROM Personeller WHERE Rol = N'Şoför';
DECLARE @TotalSofor INT = (SELECT COUNT(*) FROM #TempSoforler);

CREATE TABLE #TempKonteynerler (RowId INT IDENTITY(1,1), KonteynerID INT);
INSERT INTO #TempKonteynerler (KonteynerID) SELECT KonteynerID FROM Konteynerler;
DECLARE @TotalKonteyner INT = (SELECT COUNT(*) FROM #TempKonteynerler);

SET @i = 1;
WHILE @i <= 500
BEGIN
    DECLARE @RandAracRow INT = ROUND(RAND() * (@TotalArac - 1), 0) + 1;
    DECLARE @RandAracID INT = (SELECT AracID FROM #TempAraclar WHERE RowId = @RandAracRow);

    DECLARE @RandSoforRow INT = ROUND(RAND() * (@TotalSofor - 1), 0) + 1;
    DECLARE @RandSoforID INT = (SELECT PersonelID FROM #TempSoforler WHERE RowId = @RandSoforRow);

    DECLARE @Durum NVARCHAR(20) = CASE WHEN @i % 2 = 0 THEN N'Tamamlandı' ELSE N'Planlandı' END;

    INSERT INTO Rotalar (AracID, PersonelID, Tarih, Durum)
    VALUES (@RandAracID, @RandSoforID, DATEADD(hour, -ROUND(RAND()*100,0), GETDATE()), @Durum);
    
    DECLARE @RotaID INT = SCOPE_IDENTITY();

    -- Her rotaya 2 konteyner boşaltma detayı ekle
    DECLARE @j INT = 1;
    WHILE @j <= 2
    BEGIN
        DECLARE @RandKonRow INT = ROUND(RAND() * (@TotalKonteyner - 1), 0) + 1;
        DECLARE @RandKonteynerID INT = (SELECT KonteynerID FROM #TempKonteynerler WHERE RowId = @RandKonRow);
        
        DECLARE @toplandiMi BIT = CASE WHEN @Durum = N'Tamamlandı' THEN 1 ELSE 0 END;

        INSERT INTO RotaDetay (RotaID, KonteynerID, ToplamaSirasi, ToplandiMi)
        VALUES (@RotaID, @RandKonteynerID, @j, @toplandiMi);
        
        SET @j = @j + 1;
    END

    SET @i = @i + 1;
END

DROP TABLE #TempAraclar;
DROP TABLE #TempSoforler;
DROP TABLE #TempKonteynerler;

PRINT N'500 Rota ve 1000 Rota Detayı eklendi.';
PRINT N'İşlem başarıyla tamamlandı. Toplam 5000 veri aktarıldı!';

SELECT 
    (SELECT COUNT(*) FROM Bolgeler) AS BolgeSayisi,
    (SELECT COUNT(*) FROM Konteynerler) AS KonteynerSayisi,
    (SELECT COUNT(*) FROM Araclar) AS AracSayisi,
    (SELECT COUNT(*) FROM Personeller) AS PersonelSayisi,
    (SELECT COUNT(*) FROM Rotalar) AS RotaSayisi,
    (SELECT COUNT(*) FROM RotaDetay) AS RotaDetaySayisi;
GO
