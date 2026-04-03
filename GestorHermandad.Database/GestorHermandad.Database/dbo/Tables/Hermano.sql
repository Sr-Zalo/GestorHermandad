CREATE TABLE [dbo].[Hermano] (
    [HermanoId]   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Nombre]      NVARCHAR(100) NOT NULL,
    [Apellidos]   NVARCHAR(150) NOT NULL,
    [Direccion]   NVARCHAR(250) NOT NULL,
    [IBAN]        NVARCHAR(34) NOT NULL,
    [DNI]         NVARCHAR(9) NULL,
    [Enabled]     BIT NOT NULL DEFAULT 1,
    [IUser]       NVARCHAR(100) NULL,
    [IDate]       DATETIME NULL,
    [UUser]       NVARCHAR(100) NULL,
    [UDate]       DATETIME NULL,
    [IComments]   NVARCHAR(500) NULL,
    [UComments]   NVARCHAR(500) NULL
);
