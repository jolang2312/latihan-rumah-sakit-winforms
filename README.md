# Latihan Rumah Sakit WinForms

Projek latihan aplikasi desktop C# WinForms untuk pencatatan dan pengolahan data pasien rumah sakit dengan pemisahan kelas model.

## Fitur Utama
- **Input Data Pasien:** Form pengelolaan data pasien rumah sakit pada latihan.cs.
- **Model Kelas Terpisah:** Representasi objek data terstruktur di Class1.cs.

## Tech Stack
- **Bahasa & Framework:** C#, .NET Framework WinForms
- **Database / Backend:** In-Memory Object Collection
- **Autentikasi & Tools:** Visual Studio

## Struktur Projek
```text
latihanRumahsakit/
├── Class1.cs                   # Kelas model data
├── latihan.cs                  # Form input & tampilan data
├── Program.cs
└── latihanRumahsakit.csproj
```

## Cara Menjalankan / Build
1. Buka file `.sln` / `.slnx` atau `.csproj` menggunakan **Visual Studio** (dengan workload *.NET Desktop Development*).
2. Jika projek terhubung ke SQL Server, siapkan database lokal dan sesuaikan connection string di `App.config` atau kelas koneksi.
3. Jalankan **Restore NuGet Packages** jika diperlukan, lalu tekan **F5** atau klik **Start** untuk mem-build dan menjalankan aplikasi.
