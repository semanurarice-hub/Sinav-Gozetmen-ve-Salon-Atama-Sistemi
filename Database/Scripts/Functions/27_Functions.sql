USE SinavGozetmenSalonAtamaDB;
GO

--------------------------------------------------
-- 1) Gözetmenin Toplam Görev Sayýsýný Döndürür
--------------------------------------------------

CREATE FUNCTION fn_GozetmenGorevSayisi
(
    @GozetmenID INT
)
RETURNS INT
AS
BEGIN
    DECLARE @GorevSayisi INT;

    SELECT @GorevSayisi = COUNT(*)
    FROM SinavGozetmen
    WHERE GozetmenID = @GozetmenID;

    RETURN @GorevSayisi;
END;
GO

SELECT dbo.fn_GozetmenGorevSayisi(1) AS GorevSayisi;
GO

--------------------------------------------------
-- 2) Salonun Boþ Kapasitesini Hesaplar
--------------------------------------------------

CREATE FUNCTION fn_BosKapasite
(
    @SinavID INT
)
RETURNS INT
AS
BEGIN
    DECLARE @BosKapasite INT;

    SELECT
        @BosKapasite = SA.Kapasite - S.OgrenciSayisi
    FROM Sinav S
    INNER JOIN SinavSalon SS
        ON S.SinavID = SS.SinavID
    INNER JOIN Salon SA
        ON SS.SalonID = SA.SalonID
    WHERE S.SinavID = @SinavID;

    RETURN @BosKapasite;
END;
GO

SELECT dbo.fn_BosKapasite(1) AS BosKapasite;
GO

--------------------------------------------------
-- 3) Aktif Salon Sayýsýný Döndürür
--------------------------------------------------

CREATE FUNCTION fn_AktifSalonSayisi()
RETURNS INT
AS
BEGIN
    DECLARE @SalonSayisi INT;

    SELECT @SalonSayisi = COUNT(*)
    FROM Salon
    WHERE AktifMi = 1;

    RETURN @SalonSayisi;
END;
GO

SELECT dbo.fn_AktifSalonSayisi() AS AktifSalonSayisi;
GO