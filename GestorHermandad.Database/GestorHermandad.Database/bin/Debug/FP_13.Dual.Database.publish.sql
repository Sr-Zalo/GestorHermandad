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
Debe agregarse la columna [dbo].[Event].[LocationId] de la tabla [dbo].[Event], pero esta columna no tiene un valor predeterminado y no admite valores NULL. Si la tabla contiene datos, el script ALTER no funcionará. Para evitar esta incidencia, agregue un valor predeterminado a la columna, márquela de modo que permita valores NULL o habilite la generación de valores predeterminados inteligentes como opción de implementación.
*/

IF EXISTS (select top 1 1 from [dbo].[Event])
    RAISERROR (N'Se detectaron filas. La actualización del esquema va a terminar debido a una posible pérdida de datos.', 16, 127) WITH NOWAIT

GO
PRINT N'Quitando Restricción DEFAULT restricción sin nombre en [dbo].[Event]...';


GO
ALTER TABLE [dbo].[Event] DROP CONSTRAINT [DF__Event__Enabled__7C4F7684];


GO
PRINT N'Iniciando recompilación de la tabla [dbo].[Event]...';


GO
BEGIN TRANSACTION;

SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;

SET XACT_ABORT ON;

CREATE TABLE [dbo].[tmp_ms_xx_Event] (
    [EventId]    INT            IDENTITY (1, 1) NOT NULL,
    [Title]      NVARCHAR (50)  NOT NULL,
    [Start]      NVARCHAR (50)  NOT NULL,
    [End]        NVARCHAR (50)  NOT NULL,
    [Location]   NVARCHAR (50)  NOT NULL,
    [LocationId] INT            NOT NULL,
    [Enabled]    BIT            DEFAULT 1 NOT NULL,
    [IUser]      NVARCHAR (100) NULL,
    [IDate]      DATETIME       NULL,
    [UUser]      NVARCHAR (100) NULL,
    [UDate]      DATETIME       NULL,
    [IComments]  NVARCHAR (500) NULL,
    [UComments]  NVARCHAR (500) NULL,
    PRIMARY KEY CLUSTERED ([EventId] ASC),
    UNIQUE NONCLUSTERED ([Title] ASC)
);

IF EXISTS (SELECT TOP 1 1 
           FROM   [dbo].[Event])
    BEGIN
        SET IDENTITY_INSERT [dbo].[tmp_ms_xx_Event] ON;
        INSERT INTO [dbo].[tmp_ms_xx_Event] ([EventId], [Title], [Start], [End], [Location], [Enabled], [IUser], [IDate], [UUser], [UDate], [IComments], [UComments])
        SELECT   [EventId],
                 [Title],
                 [Start],
                 [End],
                 [Location],
                 [Enabled],
                 [IUser],
                 [IDate],
                 [UUser],
                 [UDate],
                 [IComments],
                 [UComments]
        FROM     [dbo].[Event]
        ORDER BY [EventId] ASC;
        SET IDENTITY_INSERT [dbo].[tmp_ms_xx_Event] OFF;
    END

DROP TABLE [dbo].[Event];

EXECUTE sp_rename N'[dbo].[tmp_ms_xx_Event]', N'Event';

COMMIT TRANSACTION;

SET TRANSACTION ISOLATION LEVEL READ COMMITTED;


GO
PRINT N'Creando Clave externa [dbo].[FK_Event_Location]...';


GO
ALTER TABLE [dbo].[Event] WITH NOCHECK
    ADD CONSTRAINT [FK_Event_Location] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Location] ([LocationId]);


GO
PRINT N'Comprobando los datos existentes con las restricciones recién creadas';


GO
USE [$(DatabaseName)];


GO
ALTER TABLE [dbo].[Event] WITH CHECK CHECK CONSTRAINT [FK_Event_Location];


GO
PRINT N'Actualización completada.';


GO
