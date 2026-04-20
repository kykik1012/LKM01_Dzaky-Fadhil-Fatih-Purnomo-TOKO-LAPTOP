
CREATE DATABASE PAA_LKM01;

CREATE TABLE users (
    id_user     SERIAL PRIMARY KEY,
    username    VARCHAR(100) NOT NULL UNIQUE,
    password    VARCHAR(255) NOT NULL,
    no_telpon   VARCHAR(20),
    created_at  TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at  TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    deleted_at  TIMESTAMP NULL
);

CREATE TABLE admins (
    id_admin    SERIAL PRIMARY KEY,
    username    VARCHAR(100) NOT NULL UNIQUE,
    password    VARCHAR(255) NOT NULL,
    created_at  TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at  TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE produk (
    id_produk   SERIAL PRIMARY KEY,
    nama_produk VARCHAR(200) NOT NULL,
    harga       DECIMAL(12,2) NOT NULL,
    stok        INT NOT NULL DEFAULT 0,
    created_at  TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at  TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    deleted_at  TIMESTAMP NULL
);

CREATE TABLE pembelian (
    id_pembelian SERIAL PRIMARY KEY,
    id_user      INT NOT NULL,
    total_harga  DECIMAL(14,2) NOT NULL DEFAULT 0,
    status       VARCHAR(50) NOT NULL DEFAULT 'pending',
    created_at   TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at   TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_pembelian_user FOREIGN KEY (id_user) REFERENCES users(id_user)
);

CREATE TABLE detail_pembelian (
    id_detail    SERIAL PRIMARY KEY,
    id_pembelian INT NOT NULL,
    id_produk    INT NOT NULL,
    kuantitas    INT NOT NULL,
    harga_satuan DECIMAL(12,2) NOT NULL,
    subtotal     DECIMAL(14,2) NOT NULL,
    created_at   TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at   TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_detail_pembelian FOREIGN KEY (id_pembelian) REFERENCES pembelian(id_pembelian),
    CONSTRAINT fk_detail_produk    FOREIGN KEY (id_produk)    REFERENCES produk(id_produk)
);

CREATE INDEX idx_pembelian_user   ON pembelian(id_user);
CREATE INDEX idx_detail_pembelian ON detail_pembelian(id_pembelian);
CREATE INDEX idx_detail_produk    ON detail_pembelian(id_produk);
CREATE INDEX idx_produk_nama      ON produk(nama_produk);


INSERT INTO users (username, password, no_telpon) VALUES
('budi_santoso',  'password123', '081234567890'),
('siti_rahayu',   'password123', '082345678901'),
('andi_wijaya',   'password123', '083456789012'),
('dewi_lestari',  'password123', '084567890123'),
('rizky_pratama', 'password123', '085678901234');

INSERT INTO admins (username, password) VALUES
('admin_utama',  'password123'),
('admin_toko',   'password123'),
('admin_gudang', 'password123'),
('admin_kasir',  'password123'),
('superadmin',   'password123');

INSERT INTO produk (nama_produk, harga, stok) VALUES
('Laptop ASUS VivoBook 14',  7500000.00, 20),
('Mouse Wireless Logitech',   250000.00, 50),
('Keyboard Mechanical RGB',   850000.00, 30),
('Monitor LG 24 inch',       2800000.00, 15),
('Headset Gaming HyperX',    1200000.00, 25),
('SSD Samsung 500GB',        1100000.00, 40),
('Webcam Logitech C920',      950000.00, 18);

INSERT INTO pembelian (id_user, total_harga, status) VALUES
(1, 7750000.00, 'selesai'),
(2,  250000.00, 'selesai'),
(3, 3650000.00, 'diproses'),
(4, 1200000.00, 'pending'),
(5, 8600000.00, 'selesai');

INSERT INTO detail_pembelian (id_pembelian, id_produk, kuantitas, harga_satuan, subtotal) VALUES
(1, 1, 1, 7500000.00, 7500000.00),
(1, 2, 1,  250000.00,  250000.00),
(2, 2, 1,  250000.00,  250000.00),
(3, 4, 1, 2800000.00, 2800000.00),
(3, 2, 1,  250000.00,  250000.00),
(3, 3, 1,  850000.00,  850000.00),
(4, 5, 1, 1200000.00, 1200000.00),
(5, 1, 1, 7500000.00, 7500000.00),
(5, 6, 1, 1100000.00, 1100000.00);

select * FROM admins
select * from users
select * from pembelian
select * from produk