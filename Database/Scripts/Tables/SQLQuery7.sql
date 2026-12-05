USE SinavGozetmenSalonAtamaDB;
GO

CREATE TABLE Sinav
(
    SinavID INT IDENTITY(1,1) PRIMARY KEY,
    DonemID INT NOT NULL,
    DersID INT NOT NULL,
    SinavTuru NVARCHAR(50) NOT NULL,
    Tarih DATE NOT NULL,
    BaslangicSaati TIME NOT NULL,
    SureDakika INT NOT NULL,
    OgrenciSayisi INT NOT NULL,
    Durum NVARCHAR(20) NOT NULL,

    CONSTRAINT FK_Sinav_Donem
    FOREIGN KEY (DonemID) REFERENCES dbo.AkademikDonem(DonemID),

    CONSTRAINT FK_Sinav_Ders
    FOREIGN KEY (DersID) REFERENCES dbo.Ders(DersID)
);