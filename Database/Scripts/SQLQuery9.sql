USE SinavGozetmenSalonAtamaDB;
GO

CREATE TABLE GozetmenIzin
(
    IzinID INT IDENTITY(1,1) PRIMARY KEY,
    GozetmenID INT NOT NULL,
    IzinTarihi DATE NOT NULL
);