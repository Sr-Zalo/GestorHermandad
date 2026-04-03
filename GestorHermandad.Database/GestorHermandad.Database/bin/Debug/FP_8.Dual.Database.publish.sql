/*
Script de implementación para sqldb-fpdual-dev

Una herramienta generó este código.
Los cambios realizados en este archivo podrían generar un comportamiento incorrecto y se perderán si
se vuelve a generar el código.
*/

GO
SET ANSI_NULLS, ANSI_PADDING, ANSI_WARNINGS, ARITHABORT, CONCAT_NULL_YIELDS_NULL, QUOTED_IDENTIFIER ON;

SET NUMERIC_ROUNDABORT OFF;


GO
:setvar DatabaseName "sqldb-fpdual-dev"
:setvar DefaultFilePrefix "sqldb-fpdual-dev"
:setvar DefaultDataPath "C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\DATA\"
:setvar DefaultLogPath "C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\DATA\"

GO
:on error exit
GO
/*
Detectar el modo SQLCMD y deshabilitar la ejecución del script si no se admite el modo SQLCMD.
Para volver a habilitar el script después de habilitar el modo SQLCMD, ejecute lo siguiente:
SET NOEXEC OFF; 
*/
:setvar __IsSqlCmdEnabled "True"
GO
IF N'$(__IsSqlCmdEnabled)' NOT LIKE N'True'
    BEGIN
        PRINT N'El modo SQLCMD debe estar habilitado para ejecutar correctamente este script.';
        SET NOEXEC ON;
    END


GO
USE [$(DatabaseName)];


GO
PRINT N'Creando Tabla [dbo].[Location]...';


GO
CREATE TABLE [dbo].[Location] (
    [LocationId] INT            IDENTITY (1, 1) NOT NULL,
    [Nombre]     NVARCHAR (50)  NOT NULL,
    [Direccion]  NVARCHAR (50)  NOT NULL,
    [Lat-Lon]    NVARCHAR (50)  NOT NULL,
    [Enabled]    BIT            NOT NULL,
    [IUser]      NVARCHAR (100) NULL,
    [IDate]      DATETIME       NULL,
    [UUser]      NVARCHAR (100) NULL,
    [UDate]      DATETIME       NULL,
    [IComments]  NVARCHAR (500) NULL,
    [UComments]  NVARCHAR (500) NULL,
    PRIMARY KEY CLUSTERED ([LocationId] ASC),
    UNIQUE NONCLUSTERED ([Direccion] ASC),
    UNIQUE NONCLUSTERED ([Lat-Lon] ASC),
    UNIQUE NONCLUSTERED ([Nombre] ASC)
);


GO
PRINT N'Creando Restricción DEFAULT restricción sin nombre en [dbo].[Location]...';


GO
ALTER TABLE [dbo].[Location]
    ADD DEFAULT 1 FOR [Enabled];


GO
PRINT N'Actualización completada.';


GO
