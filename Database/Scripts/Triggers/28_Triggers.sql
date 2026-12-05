USE SinavGozetmenSalonAtamaDB;
GO

CREATE TRIGGER trg_SinavEkleLog
ON Sinav
AFTER INSERT
AS
BEGIN

    INSERT INTO IslemLog
    (
        KullaniciID,
        IslemTuru,
        Aciklama,
        Tarih
    )
    SELECT
        1,
        'INSERT',
        'Yeni sýnav eklendi.',
        GETDATE()
    FROM inserted;

END;
GO
------------------------------------------------
CREATE TRIGGER trg_GozetmenIzinLog
ON GozetmenIzin
AFTER INSERT
AS
BEGIN

    INSERT INTO IslemLog
    (
        KullaniciID,
        IslemTuru,
        Aciklama,
        Tarih
    )
    SELECT
        1,
        'INSERT',
        'Gözetmen izin kaydý oluþturuldu.',
        GETDATE()
    FROM inserted;

END;
GO
------------------------------------------------
------------------------------------------------
CREATE TRIGGER trg_SinavSilmeLog
ON Sinav
AFTER DELETE
AS
BEGIN

    INSERT INTO IslemLog
    (
        KullaniciID,
        IslemTuru,
        Aciklama,
        Tarih
    )
    SELECT
        1,
        'DELETE',
        'Bir sýnav silindi.',
        GETDATE()
    FROM deleted;

END;
GO


------------------------------------------------
CREATE TRIGGER trg_SinavGuncelleLog
ON Sinav
AFTER UPDATE
AS
BEGIN

    INSERT INTO IslemLog
    (
        KullaniciID,
        IslemTuru,
        Aciklama,
        Tarih
    )
    SELECT
        1,
        'UPDATE',
        'Sýnav bilgileri güncellendi.',
        GETDATE()
    FROM inserted;

END;
GO