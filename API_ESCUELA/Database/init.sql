-- Crear la base de datos
CREATE DATABASE DBGPO71;
GO

USE DBGPO71;
GO

-- Tabla ALUMNO
CREATE TABLE ALUMNO (
    Matricula INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(60) NOT NULL,
    Apellidos VARCHAR(150) NOT NULL,
    FecNacimiento DATE NOT NULL,
    IsActivo BIT NOT NULL DEFAULT 1,
    FecRegistro SMALLDATETIME NOT NULL DEFAULT GETDATE()
);

-- Datos de prueba
INSERT INTO ALUMNO (Nombre, Apellidos, FecNacimiento, IsActivo)
VALUES ('Juan', 'Perez Garcia', '2002-05-14', 1);

INSERT INTO ALUMNO (Nombre, Apellidos, FecNacimiento, IsActivo)
VALUES ('Maria', 'Garcia Lopez', '2003-09-22', 1);
