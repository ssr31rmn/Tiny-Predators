# QA & Integration Test Report (TP-032 – TP-035) — Tiny Predators

> Dokumen catatan pengujian untuk **TP-032**, **TP-033**, **TP-034**, dan **TP-035**.
> Memisahkan hasil **audit kode/build** yang sudah diverifikasi dari **pengujian Play Mode di Unity Editor** yang harus dijalankan langsung oleh tim sebelum status diubah menjadi `Done`.

---

## 1. TP-032 — Pengujian Aturan Makan dan Pertumbuhan

**Komponen terkait:** `FishSizeRules`, `Fish`, `FishInteractionDetector`, `PlayerController`, `PlayerGrowth`, `ScoreManager`, `PlayerHealth`

| # | Skenario Uji | Hasil Audit Kode | Status Play Mode (Unity) |
|---|---|---|---|
| 1 | Player (`sizeLevel = 2`) memakan Small Fish (`sizeLevel = 1`) | `FishSizeRules.CanEat(2, 1)` = `true`; `Fish.TryConsume()` hanya 1x; `ScoreManager` +10; `PlayerGrowth` +1 | [ ] Perlu verifikasi Play Mode |
| 2 | Player mencoba memakan Medium Fish (`sizeLevel = 2`) saat masih lebih kecil/sama | `CanEat(2, 2)` = `false`; `SizeRelation.EqualSize` tidak memanggil `TryConsume()` | [ ] Perlu verifikasi Play Mode |
| 3 | Player (`sizeLevel = 2`) mencoba memakan Puffer Fish (`sizeLevel = 3`) saat masih lebih kecil | `CanEat(2, 3)` = `false`; `SizeRelation.FishIsLarger` memicu `PlayerHealth.HandleLargerFishDetected` → Player mati | [ ] Perlu verifikasi collision Play Mode |
| 4 | Player level 4 mencoba memangsa Puffer Fish (`sizeLevel = 3`) dan Tuna (`sizeLevel = 4`) | Level 4 memakan Puffer; Tuna setara ukuran dan baru dapat dimakan pada level 5. `GetRelation` memakai `player.SizeLevel`, bukan `localScale` | [x] Prefab nyata diuji; gejala gameplay intermiten belum direproduksi |
| 5 | Dua entitas berukuran sama bersentuhan | `EqualSize` tidak memicu makan maupun kematian | [ ] Perlu verifikasi Play Mode |
| 6 | Satu target bersentuhan dengan pemangsa lebih dari sekali | `Fish.TryConsume()` langsung menandai `IsConsumed = true` dan menonaktifkan GameObject | [ ] Perlu verifikasi Play Mode |
| 7 | Target sudah dimakan tetapi event collision terpanggil kembali | `TryConsume()` mengembalikan `false` bila `IsConsumed` atau `!activeInHierarchy` | [ ] Perlu verifikasi Play Mode |

**Validasi runtime:** Uji enam pasangan sintetis di local Physics2D scene menunjukkan callback collision mengonsumsi Fish `sizeLevel` 0–3 tepat satu kali dan menolak level 4–5. Uji ulang memakai prefab nyata di physics scene aktif juga berhasil: Player level 4 mengonsumsi Puffer Fish (`sizeLevel = 3`), sedangkan Predator/Tuna (`sizeLevel = 4`) ditolak karena ukurannya setara. Gejala intermiten saat gameplay normal belum dapat direproduksi; karena itu belum ada perubahan kode gameplay.

---

## 2. TP-033 — Pengujian AI dan Spawning

**Komponen terkait:** `FishMovement`, `MediumFishAI`, `PredatorAI`, `FishSpawner`, `ArenaBounds`

| # | Skenario Uji | Hasil Audit Kode | Status Play Mode (Unity) |
|---|---|---|---|
| 1 | Small Fish wander | `FishMovement` memilih arah acak tiap `directionChangeInterval` (`2.5s`) dan memantul dari dinding | [ ] Perlu verifikasi Play Mode |
| 2 | Small Fish flee dari ancaman | `RefreshThreatResponse()` mencari Player/Fish yang `CanEat` dalam radius `3.5` tiap `0.25s` dan menjauh | [ ] Perlu verifikasi Play Mode |
| 3 | Medium Fish mengejar target lebih kecil | `MediumFishAI` mencari `Fish` lebih kecil dalam radius `5` dan memanggil `SetMovementOverride` | [ ] Perlu verifikasi Play Mode |
| 4 | Predator mengejar Player dalam radius | `PredatorAI` mengejar `PlayerController` hidup dalam radius `6` bila `CanEat(predator, player)` | [ ] Perlu verifikasi Play Mode |
| 5 | Predator berhenti mengejar saat Player keluar radius (atau Player tumbuh `>= 3`) | `IsValidTarget` memeriksa `distanceSquared <= detectionRadiusSquared` dan `CanEat` | [ ] Perlu verifikasi Play Mode |
| 6 | Fish Spawner menghasilkan ikan | `FishSpawner.Start()` spawn `initialFishCount = 8`, lalu coroutine tiap `2.5s` | [x] Play Mode: 8 ikan awal muncul |
| 7 | Jumlah ikan tidak melewati batas maksimum | `ActiveFishCount` membersihkan ikan nonaktif; berhenti spawn saat `>= maximumFishCount (16)` | [ ] Perlu verifikasi Play Mode |
| 8 | Ikan spawn di luar viewport lalu masuk tanpa tertahan dinding | Spawn dipilih di luar salah satu tepi viewport; ikan mengabaikan collider `ArenaBoundary` | [x] Posisi awal dan gerak masuk teramati di Play Mode |

---

## 3. TP-034 — Pengujian Dua Mode Permainan dan UI

**Komponen terkait:** `GameManager`, `ObjectiveModeController`, `EndlessModeController`, `MainMenuController`, `GameplayHUD`, `GameEndScreen`

| # | Skenario Uji | Hasil Audit Kode | Status Play Mode (Unity) |
|---|---|---|---|
| 1 | Objective Mode dimulai dari Main Menu | `MainMenuController.StartObjectiveMode()` → `Time.timeScale = 1` → state `Playing` | [x] Entry point Play Mode berhasil; klik UI belum diuji |
| 2 | Pertumbuhan belum mencapai target dan permainan berlanjut | `CheckForVictory` hanya memicu `ShowVictory()` saat `sizeLevel >= maximumSizeLevel (5)` | [ ] Perlu verifikasi Play Mode |
| 3 | Pertumbuhan mencapai target dan Victory muncul | `SizeLevelChanged` memanggil `CheckForVictory` → `GameEndScreen` menampilkan `Victory Panel` | [ ] Perlu verifikasi Play Mode |
| 4 | Endless Mode dimulai dari Main Menu | `EndlessModeController.StartEndlessSession()` mereset skor dan memulai `Playing` | [ ] Perlu verifikasi Play Mode |
| 5 | Pertumbuhan tidak memicu Victory di Endless Mode | `ObjectiveModeController.isObjectiveSession` bernilai `false` | [ ] Perlu verifikasi Play Mode |
| 6 | Player kalah dan Game Over muncul | `PlayerHealth.PlayerDied` → `GameManager.ShowGameOver()` → `Game Over Panel` + skor akhir | [ ] Perlu verifikasi Play Mode |
| 7 | Restart memulai sesi baru tanpa sisa skor/pertumbuhan | `GameManager.RestartSession(mode)` memuat ulang scene via `SceneManager.LoadScene` | [ ] Perlu verifikasi Play Mode |
| 8 | Kembali ke Main Menu bekerja | `GameManager.ReturnToMainMenu()` menghapus `pendingRestartMode` dan memuat ulang scene | [ ] Perlu verifikasi Play Mode |
| 9 | Pause dan Resume bekerja (`Esc`) | `Esc` toggle `PauseGame()` (`timeScale = 0`) / `ResumeGame()` (`timeScale = 1`); tidak aktif di layar akhir | [ ] Perlu verifikasi Play Mode |

---

## 4. TP-035 — Daftar Bug, Perbaikan & Status Stabilitas

### Perbaikan yang Diterapkan
1. **[Minor / Edge-case] Guard `!player.IsAlive` pada `FishInteractionDetector.DetectFish`:**
   - **Gejala potensial:** Jika Player mati dan collider masih bersentuhan dengan ikan lebih kecil di physics step yang sama sebelum `Time.timeScale = 0`, `DetectFish` tetap bisa memproses makan.
   - **Perbaikan:** Menambahkan pemeriksaan `if (player == null || !player.IsAlive) return;` di `Assets/Scripts/Gameplay/FishInteractionDetector.cs`.

### Hasil Validasi Build
- `dotnet build Assembly-CSharp.csproj --no-restore`: **Build succeeded (0 Warning, 0 Error)** setelah perubahan terakhir.
- Pengujian runtime/Play Mode penuh untuk TP-032–TP-035 masih menunggu eksekusi manual di Unity Editor `6000.6.0f1` sebelum status diubah dari `Review` ke `Done`.

---

## 5. Smoke Test Integrasi Asset Enam Tier

**Cakupan:** TP-010, TP-021, dan TP-030 pada branch `feature/multidirectional-scroll-camera`.

| Pemeriksaan | Hasil |
|---|---|
| Sheet ikan dipotong menjadi frame transparan | 42 file frame dari 6 tier; setiap frame memiliki `.meta` |
| Prefab tier dan data gameplay | 6 prefab tersedia dengan `sizeLevel` 0–5 dan animator 7 frame |
| Rasio ukuran visual | Validasi keenam prefab: lebar ter-render meningkat dari 0.750 ke 1.574 unit dan mengikuti penambahan 18% ukuran dasar Player per level |
| Background | `Undersea_Background.jpeg` terpasang pada `UnderwaterBackground` |
| Smoke test Play Mode | Main Menu tampil, 8 ikan awal muncul; sampel tier 1–3 memiliki lebar yang diharapkan dan animator terpasang |
| Unity Console | 0 error kompilasi/runtime saat smoke test |

Smoke test ini tidak menggantikan pemeriksaan manual ukuran collider, animasi setiap spesies, aturan memangsa untuk semua pasangan tier, atau balancing spawn. Pemeriksaan tersebut masih perlu dilakukan sebelum task terkait dinyatakan `Done`.

---

## 6. Perubahan Spawn Tepi dan Rasio Tier

| Pemeriksaan | Hasil |
|---|---|
| Bobot spawn enam tier | Scene berisi 27/23/19/15/10/6; total 100% |
| Validasi build C# | `dotnet build Assembly-CSharp.csproj --no-restore`: 0 warning, 0 error |
| Spawn awal dan masuk viewport | Di Play Mode, 8 ikan awal muncul di luar viewport; pergerakan masuk ke viewport teramati |
| Despawn setelah keluar layar | Uji terkontrol mempertahankan ikan saat terlihat dan mengantrekan `Destroy` setelah seluruh sprite berada di luar viewport |

`FishSpawner` menempatkan ikan sepenuhnya di luar viewport pada sisi acak dan mengarahkannya ke bagian dalam. `FishMovement` baru mengantrekan penghapusan setelah ikan yang pernah terlihat sepenuhnya keluar dari viewport. Uji despawn dilakukan dengan memindahkan ikan secara terkontrol; lintasan alami penuh dan batas maksimum jumlah ikan masih perlu diverifikasi. Sesi smoke test dihentikan setelah Player yang tidak dikendalikan mencapai Game Over, sehingga uji tersebut tidak memvalidasi balancing.

---

## 7. TP-029 — Kamera Scroll Multidirectional

| Pemeriksaan | Hasil |
|---|---|
| Referensi kamera | `CameraFollow2D` pada Main Camera terhubung ke Transform Player dan SpriteRenderer background |
| Gerak dua sumbu | Di Play Mode, kamera mengikuti Player ke posisi target `(8, 0)` pada sumbu X/Y |
| Batas map | Saat Player ditempatkan di `(15, 8)`, kamera berhenti di `(9.16, 5)` dan Player tetap di viewport |
| Build dan Console | Build berhasil, 0 warning/0 error; Console Unity melaporkan 0 error runtime pada pemeriksaan |

Pengujian kamera menggunakan perpindahan posisi Player saat Play Mode; uji manual kontrol WASD dan tabrakan Player dengan keempat dinding masih perlu dilakukan sebelum TP-029 dinyatakan `Done`.
