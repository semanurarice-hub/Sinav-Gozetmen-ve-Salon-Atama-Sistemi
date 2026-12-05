USE SinavGozetmenSalonAtamaDB;
GO

CREATE PROCEDURE sp_TumSinavlariGetir
AS
BEGIN
    SELECT *
    FROM Sinav;
END;
GO


EXEC sp_TumSinavlariGetir;
GO
---------------------------------------
CREATE PROCEDURE sp_GozetmenGorevleri
    @GozetmenID INT
AS
BEGIN
    SELECT
        G.Ad,
        G.Soyad,
        D.DersAdi,
        S.Tarih,
        S.BaslangicSaati
    FROM Gozetmen G
    INNER JOIN SinavGozetmen SG
    ON G.GozetmenID = SG.GozetmenID
    INNER JOIN Sinav S
    ON SG.SinavID = S.SinavID
    INNER JOIN Ders D
    ON S.DersID = D.DersID
    WHERE G.GozetmenID = @GozetmenID;
END;
GO


EXEC sp_GozetmenGorevleri 1;
GO
-----------------------------------
CREATE PROCEDURE sp_TariheGoreSinavGetir
    @Tarih DATE
AS
BEGIN
    SELECT
        S.SinavID,
        D.DersAdi,
        S.SinavTuru,
        S.Tarih,
        S.BaslangicSaati
    FROM Sinav S
    INNER JOIN Ders D
    ON S.DersID = D.DersID
    WHERE S.Tarih = @Tarih;
END;
GO


EXEC sp_TariheGoreSinavGetir '2026-11-20';
GO
-----------------------------------------
CREATE PROCEDURE sp_SalonKapasiteKontrol
AS
BEGIN
    SELECT
        S.SinavID,
        D.DersAdi,
        S.OgrenciSayisi,
        SA.SalonAdi,
        SA.Kapasite
    FROM Sinav S
    INNER JOIN Ders D
    ON S.DersID = D.DersID
    INNER JOIN SinavSalon SS
    ON S.SinavID = SS.SinavID
    INNER JOIN Salon SA
    ON SS.SalonID = SA.SalonID
    WHERE S.OgrenciSayisi > SA.Kapasite;
END;
GO


EXEC sp_SalonKapasiteKontrol;
GO
--------------------------------------------------------
CREATE PROCEDURE sp_AktifSalonlariGetir
AS
BEGIN
    SELECT
        SalonAdi,
        Bina,
        Kat,
        Kapasite
    FROM Salon
    WHERE AktifMi = 1;
END;
GO


EXEC sp_AktifSalonlariGetir;
GO
-------------------------------------------