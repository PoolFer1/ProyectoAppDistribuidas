-- Usar base de datos existente
USE proyecto_p2_db;
GO

-- Tabla Usuarios
CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Direccion NVARCHAR(200),
    Telefono NVARCHAR(20),
    Correo NVARCHAR(100),
    Password NVARCHAR(100),
    Cedula NVARCHAR(20)
);

-- Tabla Categor�as
CREATE TABLE invent_categorias (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(500),
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE()
);

-- Tabla Proveedores
CREATE TABLE invent_proveedores (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NombreEmpresa NVARCHAR(150) NOT NULL,
    ContactoNombre NVARCHAR(100),
    Telefono NVARCHAR(20),
    Correo NVARCHAR(100),
    Direccion NVARCHAR(200),
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
);

-- Tabla Productos
CREATE TABLE invent_productos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CodigoBarra NVARCHAR(50),
    Nombre NVARCHAR(150) NOT NULL,
    Descripcion NVARCHAR(500),
    PrecioCosto DECIMAL(18,2) NOT NULL DEFAULT 0,
    PrecioVenta DECIMAL(18,2) NOT NULL DEFAULT 0,
    StockActual INT NOT NULL DEFAULT 0,
    CategoriaId INT NOT NULL,
    ProveedorId INT NOT NULL,
    FOREIGN KEY (CategoriaId) REFERENCES invent_categorias(Id),
    FOREIGN KEY (ProveedorId) REFERENCES invent_proveedores(Id)
);

-- Tabla Movimientos de Inventario
CREATE TABLE invent_movimientos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ProductoId INT NOT NULL,
    TipoMovimiento NVARCHAR(50) NOT NULL,
    Cantidad INT NOT NULL,
    FechaMovimiento DATETIME NOT NULL DEFAULT GETDATE(),
    UsuarioResponsable NVARCHAR(100),
    Observacion NVARCHAR(500),
    FOREIGN KEY (ProductoId) REFERENCES invent_productos(Id)
);

select * from invent_productos

USE proyecto_p2_db;
GO

-- Insertar categor�as de ejemplo
INSERT INTO invent_categorias (Nombre, Descripcion, FechaCreacion) VALUES
('Electr�nica', 'Productos electr�nicos', GETDATE()),
('Alimentos', 'Productos alimenticios', GETDATE()),
('Ropa', 'Vestimenta y accesorios', GETDATE());

-- Insertar proveedores de ejemplo
INSERT INTO invent_proveedores (NombreEmpresa, ContactoNombre, Telefono, Correo, Direccion, FechaRegistro) VALUES
('Tech Supply S.A.', 'Juan P�rez', '0987654321', 'juan@techsupply.com', 'Quito, Ecuador', GETDATE()),
('Food Distributors', 'Mar�a L�pez', '0991234567', 'maria@food.com', 'Guayaquil, Ecuador', GETDATE());

-- Verificar que se insertaron
SELECT * FROM invent_categorias;
SELECT * FROM invent_proveedores;

--Tabla clientes
USE proyecto_p2_db;
GO

-- Tabla Clientes
CREATE TABLE clientes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NombreCompleto NVARCHAR(150) NOT NULL,
    Cedula NVARCHAR(20),
    Telefono NVARCHAR(20),
    Correo NVARCHAR(100),
    Direccion NVARCHAR(200),
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
);
GO

USE proyecto_p2_db;
GO

-- Tabla M�todos de Pago
CREATE TABLE metodos_pago (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(500),
    Activo BIT NOT NULL DEFAULT 1,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Datos iniciales
INSERT INTO metodos_pago (Nombre, Descripcion, Activo) VALUES
('Efectivo', 'Pago en efectivo', 1),
('Transferencia Bancaria', 'Transferencia entre cuentas', 1),
('Tarjeta de Cr�dito', 'Pago con tarjeta de cr�dito', 1),
('Tarjeta de D�bito', 'Pago con tarjeta de d�bito', 1);
GO
-- Tabla Cuentas Bancarias
CREATE TABLE cuentas_bancarias (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NombreBanco NVARCHAR(150) NOT NULL,
    NumeroCuenta NVARCHAR(50) NOT NULL,
    TipoCuenta NVARCHAR(50) NOT NULL,
    SaldoActual DECIMAL(18,2) NOT NULL DEFAULT 0,
    Activo BIT NOT NULL DEFAULT 1,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    Observaciones NVARCHAR(500)
);
GO

-- Tabla Movimientos Bancarios
CREATE TABLE movimientos_bancarios (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CuentaBancariaId INT NOT NULL,
    TipoMovimiento NVARCHAR(50) NOT NULL,
    Monto DECIMAL(18,2) NOT NULL,
    Concepto NVARCHAR(255) NOT NULL,
    ReferenciaFactura NVARCHAR(100),
    FechaMovimiento DATETIME NOT NULL DEFAULT GETDATE(),
    UsuarioResponsable NVARCHAR(100),
    FOREIGN KEY (CuentaBancariaId) REFERENCES cuentas_bancarias(Id)
);
GO
-- Tabla Facturas
CREATE TABLE facturas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NumeroFactura NVARCHAR(50) NOT NULL UNIQUE,
    ClienteId INT NOT NULL,
    FechaEmision DATETIME NOT NULL DEFAULT GETDATE(),
    Subtotal DECIMAL(18,2) NOT NULL,
    Impuesto DECIMAL(18,2) NOT NULL DEFAULT 0,
    Total DECIMAL(18,2) NOT NULL,
    Estado NVARCHAR(20) NOT NULL DEFAULT 'PENDIENTE',
    Observaciones NVARCHAR(500),
    UsuarioCreador NVARCHAR(100),
    FOREIGN KEY (ClienteId) REFERENCES clientes(Id)
);
GO

-- Tabla Detalles de Factura
CREATE TABLE detalles_factura (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FacturaId INT NOT NULL,
    ProductoId INT NOT NULL,
    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(18,2) NOT NULL,
    Subtotal DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (FacturaId) REFERENCES facturas(Id) ON DELETE CASCADE,
    FOREIGN KEY (ProductoId) REFERENCES invent_productos(Id)
);
GO

-- Tabla Cuentas por Cobrar
CREATE TABLE cuentas_por_cobrar (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FacturaId INT NOT NULL,
    ClienteId INT NOT NULL,
    FechaEmision DATETIME NOT NULL DEFAULT GETDATE(),
    FechaVencimiento DATETIME,
    MontoTotal DECIMAL(18,2) NOT NULL,
    MontoPagado DECIMAL(18,2) NOT NULL DEFAULT 0,
    SaldoPendiente DECIMAL(18,2) NOT NULL,
    Estado NVARCHAR(20) NOT NULL DEFAULT 'PENDIENTE',
    FOREIGN KEY (FacturaId) REFERENCES facturas(Id),
    FOREIGN KEY (ClienteId) REFERENCES clientes(Id)
);
GO

-- Tabla Pagos
CREATE TABLE pagos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CuentaPorCobrarId INT NOT NULL,
    MetodoPagoId INT NOT NULL,
    CuentaBancariaId INT,
    MontoPagado DECIMAL(18,2) NOT NULL,
    FechaPago DATETIME NOT NULL DEFAULT GETDATE(),
    NumeroTransaccion NVARCHAR(100),
    Observaciones NVARCHAR(500),
    UsuarioRegistro NVARCHAR(100),
    FOREIGN KEY (CuentaPorCobrarId) REFERENCES cuentas_por_cobrar(Id),
    FOREIGN KEY (MetodoPagoId) REFERENCES metodos_pago(Id),
    FOREIGN KEY (CuentaBancariaId) REFERENCES cuentas_bancarias(Id)
);
GO

--Alteración en tabla inventario

ALTER TABLE invent_movimientos
ADD Motivo NVARCHAR(500);