USE SinavGozetmenSalonAtamaDB;
GO

CREATE TABLE Gozetmen
(
    GozetmenID INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciID INT NOT NULL,
    PersonelNo NVARCHAR(20) NOT NULL,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Unvan NVARCHAR(50),
    Bolum NVARCHAR(100),

    CONSTRAINT FK_Gozetmen_Kullanici
    FOREIGN KEY (KullaniciID) REFERENCES dbo.Kullanici(KullaniciID)
);