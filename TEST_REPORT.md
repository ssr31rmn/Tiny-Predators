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
| 3 | Player mencoba memakan Predator (`sizeLevel = 3`) saat masih lebih kecil | `CanEat(2, 3)` = `false`; `SizeRelation.FishIsLarger` memicu `PlayerHealth.HandleLargerFishDetected` → Player mati | [ ] Perlu verifikasi Play Mode |
| 4 | Player memakan target setelah `sizeLevel` tumbuh (`>= 3` makan Medium, `>= 4` makan Predator) | `FishInteractionDetector.GetRelation` membaca `player.SizeLevel` terkini, bukan `localScale` | [ ] Perlu verifikasi Play Mode |
| 5 | Dua entitas berukuran sama bersentuhan | `EqualSize` tidak memicu makan maupun kematian | [ ] Perlu verifikasi Play Mode |
| 6 | Satu target bersentuhan dengan pemangsa lebih dari sekali | `Fish.TryConsume()` langsung menandai `IsConsumed = true` dan menonaktifkan GameObject | [ ] Perlu verifikasi Play Mode |
| 7 | Target sudah dimakan tetapi event collision terpanggil kembali | `TryConsume()` mengembalikan `false` bila `IsConsumed` atau `!activeInHierarchy` | [ ] Perlu verifikasi Play Mode |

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
| 6 | Fish Spawner menghasilkan ikan | `FishSpawner.Start()` spawn `initialFishCount = 8`, lalu coroutine tiap `2.5s` | [ ] Perlu verifikasi Play Mode |
| 7 | Jumlah ikan tidak melewati batas maksimum | `ActiveFishCount` membersihkan ikan nonaktif; berhenti spawn saat `>= maximumFishCount (16)` | [ ] Perlu verifikasi Play Mode |
| 8 | Ikan tidak muncul di luar arena atau di dalam dinding | `spawnArea` `[-8, 8] x [-4.5, 4.5]` berada di dalam `ArenaBounds` (`±8.9 x ±5.0`) + `OverlapCircle` | [ ] Perlu verifikasi Play Mode |

---

## 3. TP-034 — Pengujian Dua Mode Permainan dan UI

**Komponen terkait:** `GameManager`, `ObjectiveModeController`, `EndlessModeController`, `MainMenuController`, `GameplayHUD`, `GameEndScreen`

| # | Skenario Uji | Hasil Audit Kode | Status Play Mode (Unity) |
|---|---|---|---|
| 1 | Objective Mode dimulai dari Main Menu | `MainMenuController.StartObjectiveMode()` → `Time.timeScale = 1` → state `Playing` | [ ] Perlu verifikasi Play Mode |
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
