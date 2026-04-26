# 🚀 YazilimOkulu.com - İlerleme Takip Dosyası (PROGRESS.md)

Bu dosya projenin teknik adımlarını mikro seviyede takip etmek için oluşturulmuştur.

---

## ✅ [Phase 1] Foundation (Altyapı) - %100 Kuruldu
- [x] **Solution Scaffold**: .NET 10 Solution ve 5 ana katmanın (src/) oluşturulması.
- [x] **Project References**: Clean Architecture bağımlılık hiyerarşisinin kurulması.
- [x] **Domain Core**: `BaseEntity`, `Course`, `Article` ve `Category` modellerinin yazılması.
- [x] **Global Config**: `.gitignore` ve PostgreSQL bağlantı şablonunun (`appsettings.json`) hazırlanması.
- [x] **CPM (Central Package Management)**: Tüm paketlerin `Directory.Packages.props` üzerinden yönetilmesi.
- [x] **System Verification**: Projenin build edilmesi ve WebAPI'nin `localhost:5150` üzerinde test edilmesi.

---

## 🏃 [Phase 2] Persistence & API Features - %0 (Sıradaki)

### 2.1. Database & EF Core Kurulumu
- [x] **EF Core Paketleri**: Merkezi paket yönetimi (CPM) ile projelere dahil edildi.
- [x] **DbContext**: `YazilimOkuluDbContext` ve DI kaydı tamamlandı.
- [x] **Fluent API**: `Course`, `Article`, `Category` için özel konfigürasyonlar yazıldı.
- [x] **Boilerplate Cleanup**: `Class1.cs` ve `WeatherForecast` yapıları temizlendi.

### 2.2. Migrations & Seed
- [ ] **Initial Migration**: İlk veritabanı şemasının kod tarafında oluşturulması.
- [ ] **Database Update**: Şemanın PostgreSQL veritabanına yansıtılması.
- [ ] **Seed Data**: Test için temel kategorilerin veritabanına otomatik eklenmesi.

---

## 📅 Gelecek Fazlar (Taslak)
- **[Phase 3] Security & Auth**: Identity ve JWT entegrasyonu.
- **[Phase 4] Web Client**: Next.js 15 projesi ve UI tasarımı.
- **[Phase 5] Mobile**: React Native kurulumu ve API bağlantıları.
- **[Phase 6] Management**: Admin kontrol paneli ve içerik yönetimi.
