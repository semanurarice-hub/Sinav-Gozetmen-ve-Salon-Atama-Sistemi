USE SinavGozetmenSalonAtamaDB;
GO

CREATE VIEW vw_SinavDetay
AS
SELECT
    S.SinavID,
    D.DersKodu,
    D.DersAdi,
    A.AkademikYil,
    A.DonemAdi,
    S.SinavTuru,
    S.Tarih,
    S.BaslangicSaati,
    S.SureDakika,
    S.OgrenciSayisi,
    S.Durum
FROM Sinav S
INNER JOIN Ders D
ON S.DersID = D.DersID
INNER JOIN AkademikDonem A
ON S.DonemID = A.DonemID;
GO


SELECT * FROM vw_SinavDetay;
GO
---------------------------------------
CREATE VIEW vw_SinavAtamaDetay
AS
SELECT
    S.SinavID,
    D.DersAdi,
    S.Tarih,
    SA.SalonAdi,
    SA.Kapasite,
    G.Ad + ' ' + G.Soyad AS Gozetmen
FROM Sinav S
INNER JOIN Ders D
ON S.DersID = D.DersID
INNER JOIN SinavSalon SS
ON S.SinavID = SS.SinavID
INNER JOIN Salon SA
ON SS.SalonID = SA.SalonID
INNER JOIN SinavGozetmen SG
ON S.SinavID = SG.SinavID
INNER JOIN Gozetmen G
ON SG.GozetmenID = G.GozetmenID;
GO


SELECT * FROM vw_SinavAtamaDetay;
Go
-------------------------------
SELECT * FROM vw_SinavDetay;

SELECT * FROM vw_SinavAtamaDetay;
GO
