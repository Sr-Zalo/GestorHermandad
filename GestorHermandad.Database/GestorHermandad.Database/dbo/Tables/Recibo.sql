CREATE TABLE [dbo].[Recibo] (
    [ReciboId]      INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [HermanoId]     INT NOT NULL,
    [Concepto]      NVARCHAR(200) NULL,
    [Importe]       DECIMAL(10,2) NOT NULL,
    [FechaEmision]  DATETIME NOT NULL DEFAULT GETDATE(),
    [FechaPago]     DATETIME NULL,
    [Estado]        TINYINT NOT NULL DEFAULT 0,
    [Enabled]       BIT NOT NULL DEFAULT 1,
    [IUser]         NVARCHAR(100) NULL,
    [IDate]         DATETIME NULL,
    [UUser]         NVARCHAR(100) NULL,
    [UDate]         DATETIME NULL,
    [IComments]     NVARCHAR(500) NULL,
    [UComments]     NVARCHAR(500) NULL,
    CONSTRAINT FK_Recibo_Hermano
        FOREIGN KEY (HermanoId) REFERENCES [dbo].[Hermano] ([HermanoId])
);