USE SinavGozetmenSalonAtamaDB;
GO
CREATE TABLE Ders
(
    DersID INT IDENTITY(1,1) PRIMARY KEY,
    DersKodu NVARCHAR(20) NOT NULL UNIQUE,
    DersAdi NVARCHAR(100) NOT NULL,
    Bolum NVARCHAR(100) NOT NULL,
    Sinif INT NOT NULL,
    Sube NVARCHAR(20),
    SorumluGozetmenID INT NOT NULL,

    CONSTRAINT FK_Ders_Gozetmen
    FOREIGN KEY (SorumluGozetmenID) REFERENCES dbo.Gozetmen(GozetmenID)
);