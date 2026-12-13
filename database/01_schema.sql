CREATE DATABASE IF NOT EXISTS crud_productos CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE crud_productos;

CREATE TABLE IF NOT EXISTS usuarios (
  id INT AUTO_INCREMENT PRIMARY KEY,
  username VARCHAR(60) NOT NULL UNIQUE,
  password_hash VARCHAR(255) NOT NULL,
  activo TINYINT(1) NOT NULL DEFAULT 1,
  creado_en TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS productos (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nombre VARCHAR(120) NOT NULL,
  descripcion VARCHAR(500) NULL,
  precio DECIMAL(10,2) NOT NULL,
  stock INT NOT NULL DEFAULT 0,
  creado_en TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  actualizado_en TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  CONSTRAINT chk_productos_precio CHECK (precio >= 0),
  CONSTRAINT chk_productos_stock CHECK (stock >= 0)
) ENGINE=InnoDB;

INSERT INTO productos (nombre, descripcion, precio, stock)
SELECT 'Teclado USB', 'Teclado básico de oficina', 15.50, 20
WHERE NOT EXISTS (SELECT 1 FROM productos WHERE nombre='Teclado USB');
INSERT INTO productos (nombre, descripcion, precio, stock)
SELECT 'Mouse óptico', 'Mouse USB de 1200 DPI', 8.90, 35
WHERE NOT EXISTS (SELECT 1 FROM productos WHERE nombre='Mouse óptico');
