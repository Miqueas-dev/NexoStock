CREATE TABLE Categorias
(
    IdCategoria INT IDENTITY(1,1) NOT NULL,
    Nombre NVARCHAR(80) NOT NULL,
    Descripcion NVARCHAR(250) NULL,
    Activo BIT NOT NULL,

    CONSTRAINT PK_Categorias
        PRIMARY KEY (IdCategoria)
);

CREATE UNIQUE INDEX IX_Categorias_Nombre
    ON Categorias (Nombre);


CREATE TABLE Clientes
(
    IdCliente INT IDENTITY(1,1) NOT NULL,
    TipoDocumento NVARCHAR(3) NOT NULL,
    NumeroDocumento NVARCHAR(11) NOT NULL,
    Nombres NVARCHAR(120) NOT NULL,
    Correo NVARCHAR(150) NULL,
    Telefono NVARCHAR(15) NULL,
    Direccion NVARCHAR(200) NULL,
    Activo BIT NOT NULL,

    CONSTRAINT PK_Clientes
        PRIMARY KEY (IdCliente)
);

CREATE UNIQUE INDEX IX_Clientes_NumeroDocumento
    ON Clientes (NumeroDocumento);


CREATE TABLE Productos
(
    IdProducto INT IDENTITY(1,1) NOT NULL,
    Nombre NVARCHAR(120) NOT NULL,
    Descripcion NVARCHAR(300) NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL,
    IdCategoria INT NOT NULL,
    Activo BIT NOT NULL,

    CONSTRAINT PK_Productos
        PRIMARY KEY (IdProducto),

    CONSTRAINT FK_Productos_Categorias_IdCategoria
        FOREIGN KEY (IdCategoria)
        REFERENCES Categorias (IdCategoria)
        ON DELETE NO ACTION
);

CREATE INDEX IX_Productos_IdCategoria
    ON Productos (IdCategoria);