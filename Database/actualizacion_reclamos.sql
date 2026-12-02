-- =====================================================================
--  Spa-Final · Actualización: Libro de Reclamaciones
--  Ejecutar UNA vez sobre una spa_db que YA EXISTE. No borra datos.
--  (Si prefieres empezar de cero, ejecuta spa_db_nuevo.sql, que ya incluye esta tabla.)
-- =====================================================================
USE `spa_db`;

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

SELECT 'Tabla Reclamos lista' AS resultado;
