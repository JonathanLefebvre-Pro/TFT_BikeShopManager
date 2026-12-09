-- Requis pour les index filtrés (WHERE ... IS NOT NULL) : sqlcmd le met à OFF par défaut
SET QUOTED_IDENTIFIER ON;
GO

USE [master]

IF DB_ID(N'bikeshopmanager') IS NULL
    CREATE DATABASE bikeshopmanager;
GO

USE bikeshopmanager;
GO

:r init_Persons.sql
GO
:r init_Stock.sql
GO
-- :r init_Shop.sql
-- GO