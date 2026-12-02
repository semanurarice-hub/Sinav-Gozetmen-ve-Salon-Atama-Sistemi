CREATE TABLE Kullanici
(
    KullaniciID INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciAdi NVARCHAR(50) NOT NULL UNIQUE,
    Sifre NVARCHAR(100) NOT NULL,
    RolID INT NOT NULL,
    AktifMi BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_Kullanici_Rol
    FOREIGN KEY (RolID) REFERENCES dbo.Rol(RolID)
);
USE SinavGozetmenSalonAtamaDB;
GO

SELECT * FROM sys.tables;