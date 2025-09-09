# be.kip Backend API

## Kurulum

### Environment Variables

1. `.env.example` dosyasını kopyalayın:

```bash
cp .env.example .env
```

2. `.env` dosyasındaki değerleri doldurun:

```bash
# Database Configuration
DB_PASSWORD=your_actual_database_password

# JWT Configuration
JWT_SIGNING_KEY=your_256_bit_jwt_signing_key_here

# External API Keys
FMP_API_KEY=your_actual_fmp_api_key
```

### Geliştirme Ortamı

1. Dependencies yükleyin:

```bash
dotnet restore
```

2. Database migration'ları çalıştırın:

```bash
dotnet ef database update
```

3. Uygulamayı çalıştırın:

```bash
dotnet run
```

## Güvenlik

Bu proje güvenlik best practice'lerini takip eder:

- Hassas veriler environment variables'da saklanır
- JWT tokenları güvenli şekilde imzalanır
- Database şifreleri hardcode edilmez
- .gitignore dosyası hassas dosyaları içerir

Detaylı güvenlik bilgileri için `SECURITY.md` dosyasını inceleyin.

## Production Deployment

Production deployment öncesi:

1. `SECURITY.md` dosyasındaki kontrol listesini tamamlayın
2. Environment variables'ları production ortamında ayarlayın
3. HTTPS'i aktif edin
4. Seed kullanıcıları devre dışı bırakın
