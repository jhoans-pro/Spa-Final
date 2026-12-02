-- =====================================================================
--  Spa-Final · Base de datos desde cero (MySQL 8)
--  - Elimina spa_db y spa_db.sql
--  - Crea spa_db con las tablas que espera el proyecto (EF Core / Pomelo)
--  - Carga datos iniciales: admin, servicios, promociones, clientes y citas de prueba
--  Accesos de prueba:  admin / Admin2026!   ·   maria@mail.com / Spa12345
--  Ejecutar completo en MySQL Workbench (rayo ⚡ "Execute all").
--  Ya incluye lo de Database/cambios_entrega.sql (no hace falta ejecutarlo aparte).
-- =====================================================================

-- ⚠ Esto BORRA todo lo que haya en esas dos bases de datos
DROP DATABASE IF EXISTS `spa_db.sql`;
DROP DATABASE IF EXISTS `spa_db`;

CREATE DATABASE `spa_db`
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_ai_ci;

USE `spa_db`;

-- ---------------------------------------------------------------------
--  Tablas
-- ---------------------------------------------------------------------

CREATE TABLE `Administradores` (
    `Id`       INT          NOT NULL AUTO_INCREMENT,
    `Usuario`  VARCHAR(50)  NOT NULL DEFAULT '',
    `Password` VARCHAR(100) NOT NULL DEFAULT '',
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UQ_Administradores_Usuario` (`Usuario`)
) ENGINE = InnoDB;

CREATE TABLE `Clientes` (
    `Id`          INT          NOT NULL AUTO_INCREMENT,
    `Dni`         VARCHAR(8)   NOT NULL DEFAULT '',
    `Nombre`      VARCHAR(50)  NOT NULL DEFAULT '',
    `Apellido`    VARCHAR(50)  NOT NULL DEFAULT '',
    `TipoCliente` VARCHAR(20)  NOT NULL DEFAULT 'Regular',
    `Correo`      VARCHAR(100) NULL,
    `Password`    VARCHAR(100) NULL,             -- hash PBKDF2, nunca texto plano
    `Telefono`    VARCHAR(9)   NULL,
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UQ_Clientes_Dni` (`Dni`),
    UNIQUE KEY `UQ_Clientes_Correo` (`Correo`)   -- permite varios NULL (clientes sin cuenta)
) ENGINE = InnoDB;

CREATE TABLE `Servicios` (
    `Id`         INT           NOT NULL AUTO_INCREMENT,
    `Nombre`     VARCHAR(100)  NOT NULL DEFAULT '',
    `PrecioBase` DECIMAL(10,2) NOT NULL DEFAULT 0,
    `Duracion`   VARCHAR(20)   NOT NULL DEFAULT '',
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UQ_Servicios_Nombre_Duracion` (`Nombre`, `Duracion`)
) ENGINE = InnoDB;

CREATE TABLE `Promociones` (
    `Id`          INT           NOT NULL AUTO_INCREMENT,
    `Nombre`      VARCHAR(100)  NOT NULL DEFAULT '',
    `Descripcion` VARCHAR(500)  NOT NULL DEFAULT '',
    `Precio`      DECIMAL(10,2) NOT NULL DEFAULT 0,
    `Imagen`      VARCHAR(200)  NOT NULL DEFAULT '',
    `FechaInicio` DATETIME(6)   NULL,
    `FechaFin`    DATETIME(6)   NULL,
    `Activa`      TINYINT(1)    NOT NULL DEFAULT 1,
    PRIMARY KEY (`Id`),
    KEY `IX_Promociones_Vigencia` (`Activa`, `FechaFin`)
) ENGINE = InnoDB;

CREATE TABLE `MensajesContacto` (
    `Id`      INT           NOT NULL AUTO_INCREMENT,
    `Nombre`  VARCHAR(60)   NOT NULL,
    `Correo`  VARCHAR(100)  NOT NULL,
    `Mensaje` VARCHAR(1000) NOT NULL,
    `Fecha`   DATETIME(6)   NOT NULL,
    PRIMARY KEY (`Id`),
    KEY `IX_MensajesContacto_Fecha` (`Fecha`)
) ENGINE = InnoDB;

-- Libro de Reclamaciones (Ley 29571 · D.S. 011-2011-PCM)
CREATE TABLE IF NOT EXISTS `Reclamos` (
    `Id`               INT           NOT NULL AUTO_INCREMENT,
    `Token`            VARCHAR(32)   NOT NULL,
    `Fecha`            DATETIME(6)   NOT NULL,
    `Nombres`          VARCHAR(60)   NOT NULL,
    `Apellidos`        VARCHAR(60)   NOT NULL,
    `TipoDocumento`    VARCHAR(10)   NOT NULL,
    `NumeroDocumento`  VARCHAR(12)   NOT NULL,
    `Domicilio`        VARCHAR(150)  NOT NULL,
    `Telefono`         VARCHAR(9)    NOT NULL,
    `Correo`           VARCHAR(100)  NOT NULL,
    `EsMenorDeEdad`    TINYINT(1)    NOT NULL DEFAULT 0,
    `Apoderado`        VARCHAR(120)  NULL,
    `TipoBien`         VARCHAR(10)   NOT NULL,
    `MontoReclamado`   DECIMAL(10,2) NULL,
    `DescripcionBien`  VARCHAR(200)  NOT NULL,
    `Tipo`             VARCHAR(10)   NOT NULL,             -- Reclamo | Queja
    `Detalle`          VARCHAR(2000) NOT NULL,
    `Pedido`           VARCHAR(1000) NOT NULL,
    `Estado`           VARCHAR(15)   NOT NULL DEFAULT 'Pendiente',
    `Respuesta`        VARCHAR(2000) NULL,
    `FechaRespuesta`   DATETIME(6)   NULL,
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UQ_Reclamos_Token` (`Token`),
    KEY `IX_Reclamos_Estado_Fecha` (`Estado`, `Fecha`)
) ENGINE = InnoDB;

CREATE TABLE `Citas` (
    `Id`               INT           NOT NULL AUTO_INCREMENT,
    `ClienteId`        INT           NOT NULL,
    `ServicioId`       INT           NOT NULL,
    `FechaHora`        DATETIME(6)   NOT NULL,
    `CantidadPersonas` INT           NOT NULL DEFAULT 1,
    `TotalFinal`       DECIMAL(10,2) NOT NULL DEFAULT 0,
    `Confirmada`       TINYINT(1)    NOT NULL DEFAULT 0,
    PRIMARY KEY (`Id`),
    UNIQUE KEY `IX_Citas_ServicioId_FechaHora` (`ServicioId`, `FechaHora`), -- evita doble reserva
    KEY `IX_Citas_FechaHora` (`FechaHora`),                                  -- reporte por período
    KEY `IX_Citas_ClienteId` (`ClienteId`),
    CONSTRAINT `FK_Citas_Clientes_ClienteId`
        FOREIGN KEY (`ClienteId`)  REFERENCES `Clientes`  (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_Citas_Servicios_ServicioId`
        FOREIGN KEY (`ServicioId`) REFERENCES `Servicios` (`Id`) ON DELETE CASCADE
) ENGINE = InnoDB;

-- ---------------------------------------------------------------------
--  Datos iniciales
-- ---------------------------------------------------------------------

-- Administrador · usuario: admin · contraseña: Admin2026!
-- (se guarda el HASH PBKDF2-SHA512, no la contraseña)
INSERT INTO `Administradores` (`Usuario`, `Password`) VALUES
('admin', 'AQAAAAIAAYagAAAAEBaaVcO301DxOZIQPxIz89I3VA+NMmVunaszktEY9Nerv4rtLPm2T0F0togfPGT4HQ==');

-- Servicios: los nombres y duraciones deben coincidir EXACTAMENTE con
-- MapaServicios (CitaController) y duracionesPorServicio (wwwroot/js/script.js)
INSERT INTO `Servicios` (`Nombre`, `PrecioBase`, `Duracion`) VALUES
('Masaje Relajante',             50.00, '30 min'),
('Masaje Relajante',             90.00, '60 min'),
('Masaje de Piedras Calientes',  65.00, '30 min'),
('Masaje de Piedras Calientes',  95.00, '60 min'),
('Masaje Descontracturante',     60.00, '30 min'),
('Masaje Descontracturante',     80.00, '60 min'),
('Facial Express',               89.00, 'Individual'),
('Facial Express',              158.00, 'Para dos'),
('Facial Profundo',              90.00, 'Individual'),
('Facial Profundo',             160.00, 'Para dos'),
('Facial Rejuvenecedor',        190.00, 'Individual'),
('Facial Rejuvenecedor',        360.00, 'Para dos'),
('Cámara a Vapor',               70.00, '30 min'),
('Cámara a Vapor',              130.00, '60 min'),
('Cámara Seca',                  70.00, '30 min'),
('Cámara Seca',                 130.00, '60 min'),
('Tina de Hidromasajes',         80.00, '30 min'),
('Tina de Hidromasajes',        150.00, '60 min');

-- Promociones (fechas relativas a hoy, sirven para probar la vigencia)
INSERT INTO `Promociones` (`Nombre`, `Descripcion`, `Precio`, `Imagen`, `FechaInicio`, `FechaFin`, `Activa`) VALUES
('Promo del Mes',      'Masaje relajante de 60 min + facial express.',            160.00, 'promo1.png',
    CURDATE() - INTERVAL 5 DAY,  CURDATE() + INTERVAL 25 DAY, 1),   -- Vigente
('Ritual Relax',       'Circuito de agua + masaje de piedras calientes.',         320.00, 'promo2.png',
    CURDATE() - INTERVAL 10 DAY, CURDATE(),                   1),   -- Vigente, termina hoy
('Promo Cumpleañero',  'Masaje para dos con descuento en tu mes de cumpleaños.',  260.00, 'promo.jpg.png',
    CURDATE() + INTERVAL 3 DAY,  CURDATE() + INTERVAL 33 DAY, 1),   -- Programada
('Campaña Invierno',   'Tina de hidromasajes + cámara a vapor.',                  180.00, 'promo1.png',
    CURDATE() - INTERVAL 40 DAY, CURDATE() - INTERVAL 1 DAY,  0);   -- Vencida

-- Clientes de prueba · contraseña de maria@mail.com y carlos@mail.com: Spa12345 (guardada como hash)
INSERT INTO `Clientes` (`Dni`, `Nombre`, `Apellido`, `TipoCliente`, `Correo`, `Password`, `Telefono`) VALUES
('12345678', 'María José', 'Pérez Rojas', 'VIP',     'maria@mail.com',
    'AQAAAAIAAYagAAAAEBO5G66T8roXsKjeQF4wdCslMl8Yoyoogu/xfzt0/w9MgQYhmc7k3wEWl6smXXqZ9w==', '987654321'),
('87654321', 'Carlos',     'Gómez',       'VIP',     'carlos@mail.com',
    'AQAAAAIAAYagAAAAEJRT9e4CRk2XD35NDnzQRJA017c/E1BO/xrTH5RN+5IqE7HAgxAUdFUCIJogOao2aw==', '912345678'),
('45678912', 'Lucía',      'Torres',      'Regular', NULL, NULL, '956789123');

-- Citas de prueba para el reporte (mes pasado, este mes y próximos días)
-- TotalFinal: VIP = precio x personas x 0.85 · Regular = precio x personas
-- Fechas relativas a hoy; si alguna cae domingo (no se atiende) se pasa al lunes
SET @d1 = DATE(DATE_FORMAT(CURDATE() - INTERVAL 1 MONTH, '%Y-%m-05'));
SET @d2 = DATE(DATE_FORMAT(CURDATE() - INTERVAL 1 MONTH, '%Y-%m-18'));
SET @d3 = DATE(DATE_FORMAT(CURDATE() - INTERVAL 1 MONTH, '%Y-%m-25'));
SET @d4 = DATE(DATE_FORMAT(CURDATE(), '%Y-%m-01'));
SET @d5 = DATE(DATE_FORMAT(CURDATE(), '%Y-%m-03'));
SET @d6 = DATE(DATE_FORMAT(CURDATE(), '%Y-%m-10'));
SET @d7 = CURDATE() + INTERVAL 2 DAY;
SET @d8 = CURDATE() + INTERVAL 4 DAY;

INSERT INTO `Citas` (`ClienteId`, `ServicioId`, `FechaHora`, `CantidadPersonas`, `TotalFinal`, `Confirmada`) VALUES
(1,  2, TIMESTAMP(@d1 + INTERVAL (DAYOFWEEK(@d1) = 1) DAY, '10:00:00'), 1,  76.50, 1),
(2,  9, TIMESTAMP(@d2 + INTERVAL (DAYOFWEEK(@d2) = 1) DAY, '15:30:00'), 1,  76.50, 1),
(3, 13, TIMESTAMP(@d3 + INTERVAL (DAYOFWEEK(@d3) = 1) DAY, '18:00:00'), 2, 140.00, 1),
(1,  4, TIMESTAMP(@d4 + INTERVAL (DAYOFWEEK(@d4) = 1) DAY, '11:00:00'), 1,  80.75, 1),
(2, 18, TIMESTAMP(@d5 + INTERVAL (DAYOFWEEK(@d5) = 1) DAY, '19:15:00'), 2, 255.00, 1),
(3,  6, TIMESTAMP(@d6 + INTERVAL (DAYOFWEEK(@d6) = 1) DAY, '16:45:00'), 1,  80.00, 1),
(1, 11, TIMESTAMP(@d7 + INTERVAL (DAYOFWEEK(@d7) = 1) DAY, '12:00:00'), 1, 161.50, 1),
(3,  2, TIMESTAMP(@d8 + INTERVAL (DAYOFWEEK(@d8) = 1) DAY, '17:30:00'), 1,  90.00, 1);

-- ---------------------------------------------------------------------
--  Verificación rápida
-- ---------------------------------------------------------------------
SELECT 'Administradores' AS tabla, COUNT(*) AS filas FROM `Administradores`
UNION ALL SELECT 'Clientes',    COUNT(*) FROM `Clientes`
UNION ALL SELECT 'Servicios',   COUNT(*) FROM `Servicios`
UNION ALL SELECT 'Promociones', COUNT(*) FROM `Promociones`
UNION ALL SELECT 'Citas',       COUNT(*) FROM `Citas`
UNION ALL SELECT 'MensajesContacto', COUNT(*) FROM `MensajesContacto`
UNION ALL SELECT 'Reclamos',    COUNT(*) FROM `Reclamos`;
