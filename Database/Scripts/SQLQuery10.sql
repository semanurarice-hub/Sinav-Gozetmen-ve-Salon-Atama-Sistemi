USE SinavGozetmenSalonAtamaDB;
GO

CREATE TABLE SinavSalon
(
    SinavSalonID INT IDENTITY(1,1) PRIMARY KEY,
    SinavID INT NOT NULL,
    SalonID INT NOT NULL
);