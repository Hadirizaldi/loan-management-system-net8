# Soal 6 - Performance & Scalability

## 1. Bagaimana meningkatkan performa API jika digunakan oleh ribuan user per hari?

Ada beberapa strategi yang akan saya terapkan:

### a. Database Optimization
- **Indexing** — Pastikan kolom yang sering digunakan untuk query (seperti `user_id`, `created_at`) sudah di-index. Saat ini sudah ada index pada `plafon` dan `tenor`, tapi `user_id` juga perlu di-index karena query `GetAllLoans` filter berdasarkan `user_id`.
- **Connection Pooling** — Gunakan connection pooling (sudah default di EF Core + Npgsql) agar tidak membuka koneksi baru setiap request.
- **Query Optimization** — Gunakan `AsNoTracking()` untuk query yang hanya membaca data (GET endpoints), karena EF Core tidak perlu melakukan change tracking.
- **Pagination** — Sudah diimplementasikan di `GetAllLoans`, sehingga tidak perlu load seluruh data sekaligus.

### b. Application Level
- **Asynchronous Programming** — Sudah diterapkan dengan `async/await` di semua endpoint, sehingga thread tidak ter-block saat menunggu I/O (database, network).
- **Response Compression** — Aktifkan Gzip/Brotli compression di middleware untuk mengurangi ukuran response yang dikirim ke client.
- **Rate Limiting** — Terapkan rate limiting agar satu user tidak bisa spam request dan membebani server. ASP.NET Core 8 sudah punya built-in rate limiting middleware.

### c. Infrastructure Level
- **Horizontal Scaling** — Deploy beberapa instance API di belakang load balancer (Nginx, AWS ALB, dll). Karena API stateless (JWT-based auth), scaling horizontal mudah dilakukan.
- **Reverse Proxy** — Gunakan Nginx atau Caddy sebagai reverse proxy untuk handle SSL termination, static file serving, dan load balancing.

---

## 2. Apakah akan menggunakan caching (misalnya Redis)? Jika ya, jelaskan implementasinya.

**Ya, saya akan menggunakan Redis** untuk caching. Berikut implementasinya:

### a. Kapan menggunakan cache?

Tidak semua data perlu di-cache. Prinsipnya: **cache data yang sering dibaca tapi jarang berubah**.

| Data | Cache? | Alasan |
|------|--------|--------|
| Hasil kalkulasi angsuran | Ya | Kalkulasi dengan input yang sama selalu menghasilkan output yang sama (deterministic) |
| Data loan per user | Ya (short TTL) | Sering diakses, tapi bisa berubah saat user create/update/delete |
| Auth token validation | Tidak | JWT sudah self-contained, tidak perlu roundtrip ke server |

### b. Implementasi di ASP.NET Core

**Step 1 — Install package dan register service:**

```csharp
// Program.cs
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "SkyworxAPI_";
});
```

**Step 2 — Gunakan di service/controller:**

```csharp
public class CalculationController : ControllerBase
{
    private readonly IDistributedCache _cache;

    [HttpPost("calculate-installment")]
    public async Task<ActionResult> CalculateInstallment([FromBody] CalculateInstallmentDto dto)
    {
        // Buat cache key dari input
        var cacheKey = $"installment:{dto.Plafon}:{dto.Bunga}:{dto.Tenor}";

        // Cek cache dulu
        var cachedResult = await _cache.GetStringAsync(cacheKey);
        if (cachedResult != null)
        {
            var cached = JsonSerializer.Deserialize<InstallmentResultDto>(cachedResult);
            return Ok(ApiResponse<InstallmentResultDto>.Ok(cached, "Success (cached)"));
        }

        // Kalau tidak ada di cache, hitung dan simpan ke cache
        var result = _calculator.Calculate(dto);
        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(result),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
            });

        return Ok(ApiResponse<InstallmentResultDto>.Ok(result));
    }
}
```

**Step 3 — Cache Invalidation:**

Saat data loan di-create, update, atau delete, invalidate cache yang terkait:

```csharp
await _cache.RemoveAsync($"loans:user:{userId}");
```

### c. Strategi Cache

- **Cache-Aside Pattern** — Application cek cache dulu, kalau miss baru query database, lalu simpan hasilnya ke cache.
- **TTL (Time-To-Live)** — Set expiration time. Untuk kalkulasi bisa lama (30 menit), untuk data loan lebih pendek (5 menit).
- **Cache Invalidation** — Saat data berubah (CUD operation), hapus cache terkait agar tidak stale.

---

## 3. Jika API perlu di-deploy dalam arsitektur microservices, bagaimana mengelolanya?

### a. Pemecahan Service

Saat ini semua ada dalam satu monolith. Jika perlu dipecah menjadi microservices:

| Service | Tanggung Jawab | Database |
|---------|---------------|----------|
| **Auth Service** | Register, login, token management | User DB |
| **Loan Service** | CRUD pengajuan kredit | Loan DB |
| **Calculation Service** | Kalkulasi angsuran, simulasi | Tidak perlu DB (stateless) |

Setiap service punya database sendiri (**Database per Service pattern**), sehingga service tidak saling bergantung pada schema database yang sama.

### b. Komunikasi Antar Service

- **Synchronous (REST/gRPC)** — Untuk komunikasi yang butuh response langsung. Contoh: Loan Service panggil Calculation Service untuk hitung angsuran saat create loan.
- **Asynchronous (Message Queue)** — Untuk event yang tidak perlu response langsung. Contoh: setelah loan dibuat, publish event `LoanCreated` ke RabbitMQ/Kafka, lalu Notification Service kirim email konfirmasi.

### c. API Gateway

Gunakan API Gateway (Ocelot, YARP, atau Kong) sebagai single entry point:

```
Client → API Gateway → Auth Service
                     → Loan Service
                     → Calculation Service
```

API Gateway menangani: routing, rate limiting, authentication, dan load balancing.

### d. Service Discovery & Orchestration

- **Docker** — Containerize setiap service.
- **Docker Compose** (development) / **Kubernetes** (production) — Untuk orchestration, auto-scaling, health check, dan rolling deployment.
- **Service Discovery** — Gunakan Consul atau Kubernetes DNS agar service bisa saling menemukan tanpa hardcode URL.

### e. Observability

Karena request tersebar di banyak service, perlu:

- **Centralized Logging** — Gunakan ELK Stack (Elasticsearch, Logstash, Kibana) atau Seq. Serilog yang sudah ada tinggal ditambahkan sink ke centralized logging.
- **Distributed Tracing** — Gunakan OpenTelemetry + Jaeger untuk trace request yang melewati beberapa service.
- **Health Checks** — Setiap service expose `/health` endpoint. Kubernetes atau load balancer gunakan ini untuk menentukan apakah service sehat.

---

# Soal 7 - System Design & Leadership

## 1. System Architecture

Arsitektur sistem pengajuan kredit skala enterprise kurang lebih seperti ini:

```
                          ┌──────────────┐
                          │   Client     │
                          │ (Web/Mobile) │
                          └──────┬───────┘
                                 │
                          ┌──────▼───────┐
                          │  API Gateway │
                          │  (Kong/YARP) │
                          └──────┬───────┘
                                 │
              ┌──────────────────┼──────────────────┐
              │                  │                  │
       ┌──────▼──────┐   ┌──────▼──────┐   ┌──────▼──────┐
       │ Auth Service │   │ Loan Service│   │ Calculation │
       │              │   │             │   │   Service   │
       └──────┬───────┘   └──────┬──────┘   └─────────────┘
              │                  │
       ┌──────▼──────┐   ┌──────▼──────┐   ┌─────────────┐
       │  User DB    │   │  Loan DB    │   │    Redis     │
       │ (PostgreSQL)│   │ (PostgreSQL)│   │   (Cache)    │
       └─────────────┘   └─────────────┘   └─────────────┘
```

Cara kerjanya:

- **Client** kirim request ke **API Gateway**. Gateway ini yang jadi pintu masuk satu-satunya. Dia yang handle routing ke service mana, validasi token JWT, rate limiting, dan load balancing.
- **Auth Service** khusus urusan register, login, dan token. Dia punya database sendiri untuk data user.
- **Loan Service** handle semua CRUD pengajuan kredit. Kalau butuh hitung angsuran, dia panggil Calculation Service via REST atau gRPC.
- **Calculation Service** ini stateless, tidak perlu database. Terima input, hitung, return hasil. Cocok di-cache karena input yang sama pasti hasilnya sama.
- **Redis** dipakai sebagai cache layer. Hasil kalkulasi dan data yang sering dibaca disimpan di sini supaya tidak selalu query ke database.

Kalau butuh notifikasi (misal email konfirmasi pengajuan), bisa ditambahkan **Message Queue** (RabbitMQ/Kafka). Loan Service publish event, Notification Service consume dan kirim email. Jadi prosesnya async, tidak blocking.

---

## 2. CI/CD & DevOps

### Pipeline CI/CD

Saya biasa pakai GitHub Actions, tapi prinsipnya sama di GitLab CI atau Jenkins.

**Continuous Integration (setiap push/PR):**
1. **Build** — `dotnet build`, pastikan tidak ada compile error
2. **Test** — jalankan unit test dan integration test
3. **Code Analysis** — static analysis pakai SonarQube atau dotnet format untuk cek code style
4. **Build Docker Image** — kalau semua pass, build image dan push ke container registry

**Continuous Deployment:**
1. **Development** — auto deploy setiap merge ke branch `develop`. Tim bisa langsung test fitur baru.
2. **Staging** — auto deploy setiap merge ke branch `staging`. Di sini QA melakukan testing lebih menyeluruh, environment-nya mirip production.
3. **Production** — deploy ke production hanya setelah approval manual (minimal 1 reviewer). Pakai rolling deployment supaya tidak ada downtime.

### Langkah Deployment yang Aman

- **Rolling Deployment** — deploy instance baru satu per satu, yang lama baru dimatikan setelah yang baru sudah healthy. Jadi user tidak merasakan downtime.
- **Database Migration** — jalankan migration sebelum deploy versi baru. Pastikan migration backward-compatible (jangan langsung drop column, tapi deprecate dulu).
- **Rollback Plan** — kalau ada masalah setelah deploy, bisa rollback ke versi sebelumnya dengan cepat. Docker image versi lama masih tersimpan di registry.
- **Environment Variables** — konfigurasi sensitif (connection string, JWT secret) disimpan di secret manager (AWS Secrets Manager, Azure Key Vault), bukan di code.

---

## 3. Leadership & Code Review

### Code Review

Cara saya melakukan code review di tim:

- **Jangan cuma cari kesalahan, tapi juga apresiasi.** Kalau ada bagian yang ditulis dengan baik, saya bilang. Ini penting supaya orang tidak takut submit PR.
- **Fokus ke hal yang penting.** Saya tidak terlalu ribut soal style (itu urusan linter/formatter). Yang saya perhatikan: apakah logic-nya benar, apakah ada potensi bug, apakah ada security issue, dan apakah bisa di-maintain ke depannya.
- **Berikan konteks kenapa, bukan cuma apa.** Daripada bilang "ini salah, ganti pakai X", lebih baik "ini bisa race condition kalau concurrent request, coba pakai X karena...". Orang jadi belajar, bukan cuma nurut.
- **Satu PR satu tujuan.** Saya minta tim bikin PR yang fokus — jangan campur fitur baru, bugfix, dan refactor dalam satu PR. Lebih gampang di-review dan lebih aman kalau perlu rollback.
- **Jangan blocking terlalu lama.** Saya usahakan review dalam 24 jam. PR yang numpuk itu menghambat velocity tim.

### Membimbing Junior Developer

- **Pair programming.** Ini cara paling efektif menurut saya. Duduk bareng, coding bareng. Junior bisa lihat langsung cara berpikir, cara debug, cara baca error. Lebih cepat nyerap dibanding baca dokumentasi.
- **Kasih task yang bertahap.** Mulai dari bugfix kecil, lalu fitur sederhana, baru pelan-pelan ke fitur yang lebih kompleks. Jangan langsung lempar task besar, nanti overwhelmed.
- **Review dengan sabar.** Di code review, saya jelaskan kenapa sesuatu perlu diubah, bukan cuma minta ganti. Kalau perlu, saya kasih contoh atau referensi.
- **Biarkan mereka struggle dulu.** Kalau junior tanya, saya tidak langsung kasih jawaban. Saya tanya balik: "sudah coba apa?", "error-nya bilang apa?", "menurut kamu kenapa?". Ini melatih problem-solving.
- **Regular 1-on-1.** Ngobrol santai tiap minggu atau dua minggu. Tanya ada blocker apa, mau belajar apa, ada feedback apa. Kadang junior tidak berani ngomong di forum, tapi mau cerita kalau privat.

---

## 4. Problem Solving Case Study

### a. Lonjakan Traffic pada API

Langkah-langkah yang saya lakukan:

1. **Identifikasi dulu** — cek monitoring (Grafana/CloudWatch). Endpoint mana yang kena? Apakah traffic legitimate atau serangan?
2. **Quick win** — aktifkan rate limiting kalau belum ada, scale horizontal (tambah instance) kalau resource server sudah mentok.
3. **Cek bottleneck** — biasanya database. Cek slow query log, pastikan index sudah optimal. Kalau query berat, pertimbangkan caching dengan Redis.
4. **Kalau serangan (DDoS)** — aktifkan WAF (Web Application Firewall), block IP yang mencurigakan di level gateway.
5. **Setelah stabil** — evaluasi. Tambahkan auto-scaling rule supaya ke depannya bisa handle lonjakan otomatis tanpa intervensi manual.

### b. Bug yang Hanya Terjadi di Production

Ini situasi yang cukup sering terjadi. Pendekatan saya:

1. **Jangan panik, jangan langsung fix di production.** Pertama, cek log di production (Serilog + centralized logging). Cari stack trace atau pattern error-nya.
2. **Reproduce.** Coba reproduce di staging dengan data dan kondisi yang mirip production. Kalau tidak bisa reproduce, tambahkan logging lebih detail di area yang dicurigai.
3. **Buat branch `hotfix/`** dari branch production. Fix bug di branch ini.
4. **Test di staging** — deploy hotfix ke staging dulu, pastikan fix-nya benar dan tidak bikin masalah baru.
5. **Deploy ke production** — setelah yakin, merge `hotfix/` ke branch production dan deploy.
6. **Merge balik** — merge branch `hotfix/` ke `staging` dan `development` juga, supaya fix-nya tidak hilang di branch lain. Urutannya: production → staging → development.
7. **Post-mortem** — setelah selesai, evaluasi kenapa bug ini lolos sampai production. Apakah perlu tambah test case? Apakah ada gap di proses review?

### c. Client Request Perubahan di Luar Requirement

Ini sering terjadi di dunia nyata. Yang saya lakukan:

1. **Dengarkan dulu.** Pahami apa yang client mau dan kenapa. Kadang yang mereka minta bukan solusi terbaik, tapi masalahnya valid.
2. **Catat dan dokumentasikan** permintaan perubahan secara jelas. Jangan cuma verbal.
3. **Impact analysis.** Analisis dampaknya: berapa effort tambahannya, apakah ada perubahan di database/arsitektur, apakah mempengaruhi timeline.
4. **Komunikasikan ke stakeholder.** Sampaikan ke PM atau stakeholder terkait: ini di luar scope awal, ini impact-nya, ini opsinya (tambah sprint, geser prioritas fitur lain, atau masukkan ke backlog).
5. **Jangan langsung bilang tidak, tapi jangan juga langsung bilang iya.** Kasih opsi yang realistis dan biarkan stakeholder yang decide prioritasnya.
6. **Kalau disetujui**, buat ticket/task baru dengan requirement yang jelas, lalu masukkan ke sprint planning seperti biasa.
