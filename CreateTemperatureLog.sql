IF DB_ID(N'TempSensorMonitor') IS NULL
    CREATE DATABASE [TempSensorMonitor];
GO

USE [TempSensorMonitor];
GO

IF OBJECT_ID(N'dbo.TemperatureLog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TemperatureLog
    (
        TemperatureLogId bigint IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_TemperatureLog PRIMARY KEY,
        MeasuredAtUtc datetime2(3) NOT NULL,
        TemperatureC real NOT NULL
    );

    CREATE INDEX IX_TemperatureLog_MeasuredAtUtc
        ON dbo.TemperatureLog (MeasuredAtUtc DESC, TemperatureLogId DESC)
        INCLUDE (TemperatureC);
END;
GO
