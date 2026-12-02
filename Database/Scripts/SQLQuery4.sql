USE SinavGozetmenSalonAtamaDB;
GO

CREATE TABLE AkademikDonem
(
    DonemID INT IDENTITY(1,1) PRIMARY KEY,
    AkademikYil NVARCHAR(9) NOT NULL,
    DonemAdi NVARCHAR(20) NOT NULL
);