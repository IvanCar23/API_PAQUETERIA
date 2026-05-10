
--Crear Base de Datos
CREATE DATABASE DBPAQ;
GO
 
USE DBPAQ;
GO
 
--Tabla Cliente
CREATE TABLE CLIENTE
(IdCliente   INT IDENTITY(1,1)  NOT NULL,
 Nombre      VARCHAR(60)        NOT NULL,
 Apellidos   VARCHAR(150)       NOT NULL,
 Telefono    VARCHAR(15)        NOT NULL,
 Email       VARCHAR(100)       NOT NULL,
 Direccion   VARCHAR(255)       NOT NULL,
 IsActivo    BIT                NOT NULL
    CONSTRAINT DF_IsActivo_CLI DEFAULT(1),
 FecRegistro SMALLDATETIME      NOT NULL
    CONSTRAINT DF_FecRegistro_CLI DEFAULT(GETDATE()),
 CONSTRAINT PK_IdCliente_CLI PRIMARY KEY(IdCliente))
GO
 
--Tabla Repartidor
CREATE TABLE REPARTIDOR
(IdRepartidor INT IDENTITY(1,1) NOT NULL,
 Nombre       VARCHAR(60)       NOT NULL,
 Apellidos    VARCHAR(150)      NOT NULL,
 Telefono     VARCHAR(15)       NOT NULL,
 IsActivo     BIT               NOT NULL
    CONSTRAINT DF_IsActivo_REP DEFAULT(1),
 FecRegistro  SMALLDATETIME     NOT NULL
    CONSTRAINT DF_FecRegistro_REP DEFAULT(GETDATE()),
 CONSTRAINT PK_IdRepartidor_REP PRIMARY KEY(IdRepartidor))
GO
 
--Tabla Paquete
CREATE TABLE PAQUETE
(IdPaquete      INT IDENTITY(2000,1) NOT NULL,
 CodigoRastreo  VARCHAR(20)          NOT NULL,
 Estado         VARCHAR(30)          NOT NULL
    CONSTRAINT DF_Estado_PAQ DEFAULT('Registrado'),
 IdRemitente    INT                  NOT NULL,
 IdDestinatario INT                  NOT NULL,
 IdRepartidor   INT                  NULL,
 IsActivo       BIT                  NOT NULL
    CONSTRAINT DF_IsActivo_PAQ DEFAULT(1),
 FecRegistro    SMALLDATETIME        NOT NULL
    CONSTRAINT DF_FecRegistro_PAQ DEFAULT(GETDATE()),
 CONSTRAINT PK_IdPaquete_PAQ    PRIMARY KEY(IdPaquete),
 CONSTRAINT FK_Remitente_PAQ    FOREIGN KEY(IdRemitente)    REFERENCES CLIENTE(IdCliente),
 CONSTRAINT FK_Destinatario_PAQ FOREIGN KEY(IdDestinatario) REFERENCES CLIENTE(IdCliente),
 CONSTRAINT FK_Repartidor_PAQ   FOREIGN KEY(IdRepartidor)   REFERENCES REPARTIDOR(IdRepartidor))
GO
 
--Tabla Notificacion
CREATE TABLE NOTIFICACION
(IdNotificacion INT IDENTITY(1,1) NOT NULL,
 IdPaquete      INT               NOT NULL,
 Mensaje        VARCHAR(320)      NOT NULL,
 Estatus        VARCHAR(20)       NOT NULL
    CONSTRAINT DF_Estatus_NOT DEFAULT('PENDIENTE'),
 FecEnvio       SMALLDATETIME     NOT NULL
    CONSTRAINT DF_FecEnvio_NOT DEFAULT(GETDATE()),
 CONSTRAINT PK_IdNotificacion_NOT PRIMARY KEY(IdNotificacion),
 CONSTRAINT FK_Paquete_NOT        FOREIGN KEY(IdPaquete) REFERENCES PAQUETE(IdPaquete))
GO

-- Datos de prueba
INSERT INTO CLIENTE(Nombre, Apellidos, Telefono, Email, Direccion)
 VALUES('Pedro', 'Garcia Lopez', '9876543210', 'pedro45@gmail.com', 'Rea 112.Col.Anzures')

 INSERT INTO CLIENTE(Nombre, Apellidos, Telefono, Email, Direccion)
 VALUES('Manuel', 'Perez Rios', '0123456789', 'mau5@gmail.com', 'Titan 115.Col.Pinos')

