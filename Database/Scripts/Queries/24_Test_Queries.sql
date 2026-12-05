USE SinavGozetmenSalonAtamaDB;
GO


-- 1) Gözetmenleri Listeleme
SELECT *
FROM Gozetmen;


-- 2) Ders ve Sorumlu Gözetmen Bilgisi
SELECT 
    D.DersID,
    D.DersKodu,
    D.DersAdi,
    G.Ad,
    G.Soyad,
    G.Unvan
FROM Ders D
INNER JOIN Gozetmen G
ON D.SorumluGozetmenID = G.GozetmenID;


-- 3) Sýnav + Ders + Akademik Dönem Bilgisi
SELECT
    S.SinavID,
    D.DersAdi,
    D.DersKodu,
    A.AkademikYil,
    A.DonemAdi,
    S.SinavTuru,
    S.Tarih,
    S.BaslangicSaati,
    S.SureDakika
FROM Sinav S
INNER JOIN Ders D
ON S.DersID = D.DersID
INNER JOIN AkademikDonem A
ON S.DonemID = A.DonemID;


-- 4) Sýnav + Salon Bilgisi
SELECT
    S.SinavID,
    D.DersAdi,
    S.SinavTuru,
    S.Tarih,
    SA.SalonAdi,
    SA.Bina,
    SA.Kat,
    SA.Kapasite
FROM Sinav S
INNER JOIN Ders D
ON S.DersID = D.DersID
INNER JOIN SinavSalon SS
ON S.SinavID = SS.SinavID
INNER JOIN Salon SA
ON SS.SalonID = SA.SalonID;


-- 5) Sýnav + Gözetmen Bilgisi
SELECT
    S.SinavID,
    D.DersAdi,
    S.SinavTuru,
    S.Tarih,
    G.Ad,
    G.Soyad,
    G.Unvan
FROM Sinav S
INNER JOIN Ders D
ON S.DersID = D.DersID
INNER JOIN SinavGozetmen SG
ON S.SinavID = SG.SinavID
INNER JOIN Gozetmen G
ON SG.GozetmenID = G.GozetmenID;


-- 6) Tam Sýnav Raporu
-- Sýnav + Ders + Salon + Gözetmen
SELECT
    D.DersAdi,
    S.SinavTuru,
    S.Tarih,
    S.BaslangicSaati,
    SA.SalonAdi,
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


-- 7) Salon Kapasitesi Yetersiz Sýnav Kontrolü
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


-- 8) Gözetmenlerin Görev Listesi
SELECT
    G.Ad,
    G.Soyad,
    COUNT(SG.SinavID) AS GorevSayisi
FROM Gozetmen G
LEFT JOIN SinavGozetmen SG
ON G.GozetmenID = SG.GozetmenID
GROUP BY
    G.Ad,
    G.Soyad;


-- 9) Aktif Salonlarý Listeleme
SELECT
    SalonAdi,
    Bina,
    Kat,
    Kapasite
FROM Salon
WHERE AktifMi = 1;


-- 10) Belirli Tarihteki Sýnavlarý Listeleme
SELECT
    S.SinavID,
    D.DersAdi,
    S.Tarih,
    S.BaslangicSaati
FROM Sinav S
INNER JOIN Ders D
ON S.DersID = D.DersID
WHERE S.Tarih = '2026-11-20';