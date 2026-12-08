IF DB_ID(N'ProductosDB') IS NULL
    CREATE DATABASE ProductosDB;
GO

USE ProductosDB;
GO

IF OBJECT_ID(N'dbo.Categorias', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categorias (
        Id          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Nombre      NVARCHAR(50)  NOT NULL,
        Descripcion NVARCHAR(200) NULL
    );
    CREATE UNIQUE INDEX IX_Categorias_Nombre ON dbo.Categorias (Nombre);
END
GO

IF OBJECT_ID(N'dbo.Productos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Productos (
        Id            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Nombre        NVARCHAR(100) NOT NULL,
        Descripcion   NVARCHAR(200) NULL,
        Precio        DECIMAL(10,2) NOT NULL,
        Stock         INT           NOT NULL DEFAULT 0,
        FechaRegistro DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
        CategoriaId   INT           NOT NULL,
        CONSTRAINT CK_Productos_Precio CHECK (Precio > 0),
        CONSTRAINT CK_Productos_Stock CHECK (Stock >= 0),
        CONSTRAINT FK_Productos_Categorias FOREIGN KEY (CategoriaId) REFERENCES dbo.Categorias (Id)
    );
    CREATE UNIQUE INDEX IX_Productos_Nombre ON dbo.Productos (Nombre);
    CREATE INDEX IX_Productos_CategoriaId ON dbo.Productos (CategoriaId);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categorias)
    INSERT INTO dbo.Categorias (Nombre, Descripcion) VALUES
        (N'Periféricos', N'Mouse, teclados y similares'),
        (N'Computadoras', N'Laptops y monitores'),
        (N'Software', N'Licencias y programas');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Productos)
    INSERT INTO dbo.Productos (Nombre, Descripcion, Precio, Stock, CategoriaId) VALUES
        (N'Mouse inalámbrico', N'Mouse óptico 2.4 GHz', 85000, 25, 1),
        (N'Teclado mecánico', N'Switches rojos', 320000, 10, 1),
        (N'Laptop 14', N'8 GB RAM, 256 GB SSD', 3200000, 4, 2),
        (N'Monitor 24', N'Full HD 75 Hz', 950000, 5, 2);
GO
