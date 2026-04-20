# Toko API

REST API sederhana untuk sistem toko online yang mencakup manajemen user, produk, dan transaksi pembelian.

## Teknologi yang Digunakan

- **Bahasa** : C#
- **Framework** : ASP.NET Core 8 Web API
- **Database** : PostgreSQL
- **Autentikasi** : JWT Bearer Token
- **Dokumentasi** : Swagger / OpenAPI
- **Library** : Npgsql (koneksi PostgreSQL langsung tanpa ORM)

## Langkah Instalasi

### Prasyarat

- .NET 8 SDK
- PostgreSQL (berjalan di localhost:5432)
- Visual Studio 2022

### Cara Menjalankan Project

1. Clone repository ini

```bash
   git clone <url-repository>
   cd LKM01_Dzaky
```

2. Import database

```bash
   psql -U postgres -f database.sql
```

3. Sesuaikan connection string di `appsettings.json`

```json
   "WebApiDatabase": "Host=localhost;Port=5432;Database=toko_api;Username=postgres;Password=yourpassword"
```

4. Jalankan project

```bash
   dotnet run
```

   Atau tekan tombol **Start** (F5) di Visual Studio 2022.

5. Buka Swagger UI di browser

## Cara Import Database

1. Buka terminal / command prompt
2. Jalankan perintah berikut

```bash
   psql -U postgres -f database.sql
```

3. Atau buka file `database.sql` menggunakan **pgAdmin**, lalu jalankan semua query di dalamnya.

## Cara Menggunakan API (Autentikasi)

1. Gunakan endpoint **POST /api/auth/login** atau **POST /api/auth/admin/login**
2. Masukkan username dan password pada request body
3. Salin token yang ada di dalam response
4. Klik tombol **Authorize** di Swagger
5. Masukkan token dengan format berikut
6. Setelah itu semua endpoint yang memerlukan autentikasi dapat digunakan

> Password untuk semua akun sample data adalah `password123`

## Struktur Folder
LKM01_Dzaky/
├── LKM01_Dzaky.csproj
├── Program.cs
├── appsettings.json
├── database.sql
├── WeatherForecast.cs
├── Contexts/
│   ├── AdminContext.cs
│   ├── DetailPembelianContext.cs
│   ├── PembelianContext.cs
│   ├── ProductContext.cs
│   └── UserContext.cs
├── Controllers/
│   ├── AdminController.cs
│   ├── AuthController.cs
│   ├── DetailPembelianController.cs
│   ├── PembelianController.cs
│   ├── ProdukController.cs
│   ├── UserController.cs
│   └── WeatherForecastController.cs
├── Helpers/
│   └── SqlDbHelper.cs
└── Models/
├── Admins.cs
├── DetailPembelians.cs
├── LoginDto.cs
├── Pembelians.cs
├── Products.cs
└── Users.cs
## Daftar Endpoint

### Auth

| Method | URL | Keterangan | Role |
|--------|-----|------------|------|
| POST | /api/auth/register | Register user baru | Public |
| POST | /api/auth/login | Login sebagai user | Public |
| POST | /api/auth/admin/login | Login sebagai admin | Public |

### User

| Method | URL | Keterangan | Role |
|--------|-----|------------|------|
| GET | /api/user/read | Lihat semua user | Admin |
| GET | /api/user/read/{id} | Lihat detail user by ID | Admin, User |
| PUT | /api/user/update/{id} | Update no_telpon user | Admin |
| DELETE | /api/user/delete/{id} | Hapus user (soft delete) | Admin |

### Admin

| Method | URL | Keterangan | Role |
|--------|-----|------------|------|
| GET | /api/admin/read | Lihat semua admin | Admin |

### Produk

| Method | URL | Keterangan | Role |
|--------|-----|------------|------|
| GET | /api/produk/read | Lihat semua produk | Admin, User |
| GET | /api/produk/read/{id} | Lihat detail produk by ID | Admin, User |
| POST | /api/produk/create | Tambah produk baru | Admin |
| PUT | /api/produk/update/{id} | Update data produk | Admin |
| DELETE | /api/produk/delete/{id} | Hapus produk (soft delete) | Admin |

### Pembelian

| Method | URL | Keterangan | Role |
|--------|-----|------------|------|
| GET | /api/pembelian/read | Lihat semua pembelian | Admin, User |
| GET | /api/pembelian/read/{id} | Lihat detail pembelian by ID | Admin, User |
| POST | /api/pembelian/create | Buat pembelian baru (kosong) | User |
| PUT | /api/pembelian/status/{id} | Update status pembelian | Admin |
| DELETE | /api/pembelian/delete/{id} | Hapus pembelian | Admin |

### Detail Pembelian

| Method | URL | Keterangan | Role |
|--------|-----|------------|------|
| GET | /api/detail/read/{idPembelian} | Lihat item dalam pembelian | Admin, User |
| POST | /api/detail/create | Tambah item ke pembelian | User |

## Alur Transaksi Pembelian

1. User login dan mendapatkan token
2. User memanggil **POST /api/pembelian/create** untuk membuat ID pembelian baru
3. User memanggil **POST /api/detail/create** untuk menambahkan produk ke pembelian tersebut (bisa dipanggil berkali-kali untuk produk berbeda)
4. Admin mengubah status pembelian melalui **PUT /api/pembelian/status/{id}**

## Video Presentasi

[[Link video YouTube](https://youtu.be/x2PrnVzaCUw)]
