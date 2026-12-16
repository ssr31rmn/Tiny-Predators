# Tiny Predators

**Tiny Predators** adalah game **2D Arcade Survival** single-player bertema kehidupan bawah laut untuk **PC / Windows**, dibangun menggunakan **Unity 6.6 (`6000.6.0f1`)** dengan template **Universal 2D** dan **C#**.

Pemain mengendalikan seekor ikan kecil di arena bawah laut, memangsa ikan yang berukuran lebih kecil untuk memperoleh skor dan bertumbuh, serta menghindari ikan yang lebih besar agar tidak dimangsa.

---

## Mode Permainan

1. **Objective Mode**
   - Selesaikan tiga level dalam satu sesi dengan target skor kumulatif **100 / 300 / 500**.
   - Level 1 meminta Player tumbuh ke level 3; Level 2 meminta 4 ikan sedang; Level 3 meminta level 5 dan 1 ikan besar.
   - Setiap level mengubah komposisi spawn dan warna latar; skor dan ukuran ikan tetap terbawa saat berpindah level.
   - Ikan memiliki enam tier dengan skor **10 / 25 / 50 / 80 / 120 / 175**; tier 4-6 terbuka bertahap saat Player tumbuh.
   - Untuk menang, selesaikan semua objective dan capai skor 500 serta growth level 5.
   - Jika pemain dimangsa ikan lebih besar sebelum target tercapai, permainan berakhir dengan **Game Over**.
2. **Endless Mode**
   - Tidak ada target kemenangan; pemain bertahan hidup dan mengumpulkan skor setinggi mungkin.
   - Permainan berakhir dengan **Game Over** saat pemain dimangsa.

---

## Kontrol

| Tombol | Fungsi |
|---|---|
| `W` / `A` / `S` / `D` | Menggerakkan ikan ke atas, kiri, bawah, dan kanan |
| `Esc` | Pause / Resume permainan saat sesi berlangsung |
| Mouse (Klik) | Memilih mode di Main Menu serta tombol `RESTART` / `MAIN MENU` di layar akhir |

---

## Spesifikasi Teknis

- **Engine:** Unity `6000.6.0f1` (Universal 2D)
- **Bahasa:** C#
- **Platform Target:** PC / Windows (Standalone)
- **Resolusi Default:** `1920 × 1080` (Fullscreen Window)
- **Input Handling:** `activeInputHandler: 2` (Both — Input Manager lama untuk kontrol Player/Pause & Input System UI untuk menu/tombol)
- **Scene Utama:** `Assets/Scenes/SampleScene.unity`

---

## Cara Menjalankan di Unity Editor

1. Clone atau buka repository ini menggunakan **Unity Hub** dengan **Unity Editor `6000.6.0f1`**.
2. Buka scene `Assets/Scenes/SampleScene.unity`.
3. Tekan tombol **Play** untuk memulai dari **Main Menu**.

---

## Cara Membuat & Menjalankan Windows Build

1. Di Unity Editor, buka **`File > Build Profiles`** (atau **`File > Build Settings`**).
2. Pastikan platform target adalah **Windows** (`PC, Mac & Linux Standalone`) dan `Assets/Scenes/SampleScene.unity` tercentang di daftar Scene.
3. Klik **Build**, lalu pilih folder output lokal (misalnya `Builds/` — folder ini sudah diabaikan oleh `.gitignore`).
4. Setelah selesai, jalankan **`Tiny Predators.exe`** di luar Unity Editor untuk menguji Main Menu, kedua mode permainan, Pause (`Esc`), Restart, dan layar akhir.

---

## Struktur Proyek

```text
TinyPredators/
├── Assets/
│   ├── Prefabs/
│   │   ├── Fish/          # SmallFish, MediumFish, Predator
│   │   └── Player/        # Player
│   ├── Scenes/
│   │   └── SampleScene.unity
│   ├── Scripts/
│   │   ├── Fish/          # Fish, FishMovement, MediumFishAI, PredatorAI
│   │   ├── Gameplay/      # FishInteractionDetector, FishSwimAnimation, UnderwaterAmbience, GameplayAudioFeedback
│   │   ├── Managers/      # GameManager, Mode Controllers, FishSpawner, ScoreManager, UI
│   │   └── Player/        # PlayerController, PlayerGrowth, PlayerHealth
│   ├── Settings/          # URP 2D & Input Actions
│   └── Sprites/           # Karakter ikan & background bawah laut
├── Packages/
├── ProjectSettings/
├── ASSET_CREDITS.md       # Sumber & lisensi aset visual
├── TEST_REPORT.md         # Catatan audit & skenario uji QA (TP-032–TP-035)
├── FINAL_REVIEW.md        # Checklist verifikasi build & pengumpulan akhir (TP-041–TP-043)
├── PRD.md                 # Product Requirements Document
├── TASKS.md               # Daftar task TP-001–TP-043
├── WORKFLOW.md            # Pembagian tim & standar kolaborasi Git
├── PROJECT_GUIDE.md       # Panduan handoff proyek
└── AI-CONTEXT.md          # Konteks & batasan untuk AI assistant
```

---

## Lisensi & Atribusi Aset

Daftar lengkap sumber dan lisensi aset visual serta audio prosedural tersedia pada [ASSET_CREDITS.md](ASSET_CREDITS.md).
