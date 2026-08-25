USE [master]
GO

IF DB_ID(N'GPB_PathoSoft') IS NULL
BEGIN
    CREATE DATABASE [GPB_PathoSoft];
END
GO

USE [GPB_PathoSoft]
GO
