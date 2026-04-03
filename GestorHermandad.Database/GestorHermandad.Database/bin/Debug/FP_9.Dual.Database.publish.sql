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
/*
Se está quitando la columna [dbo].[Location].[Lat-Lon]; puede que se pierdan datos.

Debe agregarse la columna [dbo].[Location].[LatLon] de la tabla [dbo].[Location], pero esta columna no tiene un valor predeterminado y no admite valores NULL. Si la tabla contiene datos, el script ALTER no funcionará. Para evitar esta incidencia, agregue un valor predeterminado a la columna, márquela de modo que permita valores NULL o habilite la generación de valores predeterminados inteligentes como opción de implementación.
*/

IF EXISTS (select top 1 1 from [dbo].[Location])
    RAISERROR (N'Se detectaron filas. La actualización del esquema va a terminar debido a una posible pérdida de datos.', 16, 127) WITH NOWAIT

GO
PRINT N'Quitando Restricción DEFAULT restricción sin nombre en [dbo].[Location]...';


GO
ALTER TABLE [dbo].[Location] DROP CONSTRAINT [DF__Location__Enable__72C60C4A];


GO
PRINT N'Iniciando recompilación de la tabla [dbo].[Location]...';


GO
BEGIN TRANSACTION;

SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;

SET XACT_ABORT ON;

CREATE TABLE [dbo].[tmp_ms_xx_Location] (
    [LocationId] INT            IDENTITY (1, 1) NOT NULL,
    [Nombre]     NVARCHAR (50)  NOT NULL,
    [Direccion]  NVARCHAR (50)  NOT NULL,
    [LatLon]     NVARCHAR (50)  NOT NULL,
    [Enabled]    BIT            DEFAULT 1 NOT NULL,
    [IUser]      NVARCHAR (100) NULL,
    [IDate]      DATETIME       NULL,
    [UUser]      NVARCHAR (100) NULL,
    [UDate]      DATETIME       NULL,
    [IComments]  NVARCHAR (500) NULL,
    [UComments]  NVARCHAR (500) NULL,
    PRIMARY KEY CLUSTERED ([LocationId] ASC),
    UNIQUE NONCLUSTERED ([Nombre] ASC),
    UNIQUE NONCLUSTERED ([Direccion] ASC),
    UNIQUE NONCLUSTERED ([LatLon] ASC)
);

IF EXISTS (SELECT TOP 1 1 
           FROM   [dbo].[Location])
    BEGIN
        SET IDENTITY_INSERT [dbo].[tmp_ms_xx_Location] ON;
        INSERT INTO [dbo].[tmp_ms_xx_Location] ([LocationId], [Nombre], [Direccion], [Enabled], [IUser], [IDate], [UUser], [UDate], [IComments], [UComments])
        SELECT   [LocationId],
                 [Nombre],
                 [Direccion],
                 [Enabled],
                 [IUser],
                 [IDate],
                 [UUser],
                 [UDate],
                 [IComments],
                 [UComments]
        FROM     [dbo].[Location]
        ORDER BY [LocationId] ASC;
        SET IDENTITY_INSERT [dbo].[tmp_ms_xx_Location] OFF;
    END

DROP TABLE [dbo].[Location];

EXECUTE sp_rename N'[dbo].[tmp_ms_xx_Location]', N'Location';

COMMIT TRANSACTION;

SET TRANSACTION ISOLATION LEVEL READ COMMITTED;


GO
PRINT N'Actualización completada.';


GO
