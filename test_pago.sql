USE proyecto_p2_db;
GO

-- Verificar la tabla pagos existe
SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'pagos';
GO

-- Ver estructura de la tabla
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, CHARACTER_MAXIMUM_LENGTH 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'pagos';
GO

-- Ver datos existentes
SELECT * FROM pagos;
GO

-- Verificar que existe una cuenta por cobrar pendiente
SELECT TOP 1 * FROM cuentas_por_cobrar WHERE Estado = 'PENDIENTE';
GO

-- Verificar métodos de pago
SELECT * FROM metodos_pago;
GO

-- Verificar cuentas bancarias
SELECT * FROM cuentas_bancarias;
GO
