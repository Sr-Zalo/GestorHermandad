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
PRINT N'Creando Tabla [dbo].[Trailer]...';


GO
CREATE TABLE [dbo].[Trailer] (
    [TrailerId]  INT            IDENTITY (1, 1) NOT NULL,
    [Matricula]  NVARCHAR (50)  NOT NULL,
    [PesoMax]    INT            NOT NULL,
    [Disponible] BIT            NOT NULL,
    [Enabled]    BIT            NOT NULL,
    [IUser]      NVARCHAR (100) NULL,
    [IDate]      DATETIME       NULL,
    [UUser]      NVARCHAR (100) NULL,
    [UDate]      DATETIME       NULL,
    [IComments]  NVARCHAR (500) NULL,
    [UComments]  NVARCHAR (500) NULL,
    PRIMARY KEY CLUSTERED ([TrailerId] ASC),
    UNIQUE NONCLUSTERED ([Matricula] ASC)
);


GO
PRINT N'Creando Tabla [dbo].[Vehicle]...';


GO
CREATE TABLE [dbo].[Vehicle] (
    [VehicleId] INT            IDENTITY (1, 1) NOT NULL,
    [Matricula] NVARCHAR (50)  NOT NULL,
    [Tipo]      NVARCHAR (20)  NOT NULL,
    [TrailerId] INT            NULL,
    [Enabled]   BIT            NOT NULL,
    [IUser]     NVARCHAR (100) NULL,
    [IDate]     DATETIME       NULL,
    [UUser]     NVARCHAR (100) NULL,
    [UDate]     DATETIME       NULL,
    [IComments] NVARCHAR (500) NULL,
    [UComments] NVARCHAR (500) NULL,
    PRIMARY KEY CLUSTERED ([VehicleId] ASC),
    UNIQUE NONCLUSTERED ([Matricula] ASC)
);


GO
PRINT N'Creando Restricción DEFAULT restricción sin nombre en [dbo].[Trailer]...';


GO
ALTER TABLE [dbo].[Trailer]
    ADD DEFAULT 1 FOR [Disponible];


GO
PRINT N'Creando Restricción DEFAULT restricción sin nombre en [dbo].[Trailer]...';


GO
ALTER TABLE [dbo].[Trailer]
    ADD DEFAULT 1 FOR [Enabled];


GO
PRINT N'Creando Restricción DEFAULT restricción sin nombre en [dbo].[Vehicle]...';


GO
ALTER TABLE [dbo].[Vehicle]
    ADD DEFAULT 1 FOR [Enabled];


GO
PRINT N'Creando Clave externa [dbo].[FK_Vehicle_Trailer]...';


GO
ALTER TABLE [dbo].[Vehicle] WITH NOCHECK
    ADD CONSTRAINT [FK_Vehicle_Trailer] FOREIGN KEY ([TrailerId]) REFERENCES [dbo].[Trailer] ([TrailerId]);


GO
PRINT N'Comprobando los datos existentes con las restricciones recién creadas';


GO
USE [$(DatabaseName)];


GO
ALTER TABLE [dbo].[Vehicle] WITH CHECK CHECK CONSTRAINT [FK_Vehicle_Trailer];


GO
PRINT N'Actualización completada.';


GO
