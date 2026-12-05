USE SinavGozetmenSalonAtamaDB;
GO

CREATE TABLE SinavGozetmen
(
    SinavGozetmenID INT IDENTITY(1,1) PRIMARY KEY,
    SinavID INT NOT NULL,
    GozetmenID INT NOT NULL
);