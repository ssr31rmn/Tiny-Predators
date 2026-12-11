# Final Review & Delivery Checklist (TP-041 – TP-043) — Tiny Predators

> Dokumen penutupan proyek dan verifikasi akhir sebelum demonstrasi/pengumpulan.
> Memisahkan hal yang sudah diverifikasi melalui kode/konfigurasi dari verifikasi akhir yang wajib dijalankan pada Windows Build (`.exe`) di luar Unity Editor.

---

## 1. Status Keseluruhan Proyek

- **Kompilasi C# (`dotnet build Assembly-CSharp.csproj --no-restore`):** Lolos (**0 Warning, 0 Error**).
- **Build Configuration (`ProjectSettings` & `EditorBuildSettings`):**
  - `Assets/Scenes/SampleScene.unity` terdaftar & aktif (`enabled: 1`).
  - `productName`: `Tiny Predators`, `companyName`: `Tiny Predators Team`.
  - Resolusi default: `1920 × 1080` (`fullscreenMode: 1`), `activeInputHandler: 2`.
- **Dokumentasi Pengumpulan:**
  - [README.md](README.md) — deskripsi game, mode, kontrol, versi Unity, cara build & struktur proyek.
  - [ASSET_CREDITS.md](ASSET_CREDITS.md) — sumber dan lisensi aset visual (`CC0` Kenney Fish Pack, background, dan aset prosedural).
  - [TEST_REPORT.md](TEST_REPORT.md) — daftar skenario uji TP-032–TP-035 dan perbaikan bug.

---

## 2. Checklist Windows Build (TP-041)

Jalankan langkah berikut di Windows setelah build dari `File > Build Profiles`:

- [ ] Build Windows menghasilkan executable (`Tiny Predators.exe`) ke folder `Builds/` tanpa error.
- [ ] Executable dapat dijalankan di luar Unity Editor.
- [ ] **Main Menu:** tampil jelas; tombol `OBJECTIVE MODE` dan `ENDLESS MODE` berfungsi.
- [ ] **Objective Mode:** bergerak dengan `WASD`, memangsa ikan lebih kecil, tumbuh hingga level maksimum (`5/5`), dan layar **Victory** muncul dengan skor akhir yang benar.
- [ ] **Endless Mode:** bertahan hidup, skor terus bertambah, tumbuh tidak memicu Victory, dan saat dimangsa Predator muncul layar **Game Over** dengan skor akhir.
- [ ] **Pause, Restart & Navigasi:** tombol `Esc` menghentikan/melanjutkan permainan, tombol `RESTART` mereset skor & level ke awal, dan tombol `MAIN MENU` kembali ke menu utama.
- [ ] **Audio & Visual:** gelembung ambience, animasi berenang, SFX prosedural, efek makan (`EatBurstFX`), dan batas arena (`ArenaBounds`) berjalan baik pada `1920 × 1080`.

---

## 3. Kriteria Minimum Final Review (TP-043)

- [x] Seluruh fitur wajib (`Must-have` di `PRD.md`) telah terimplementasi di kode & scene.
- [x] `README.md`, `ASSET_CREDITS.md`, `TEST_REPORT.md`, dan `TASKS.md` tersedia dan rapi.
- [x] Tidak ada error kompilasi C# yang diketahui.
- [ ] Seluruh skenario pada `TEST_REPORT.md` dan Windows Build (`.exe`) telah diuji langsung oleh tim.
- [ ] Seluruh branch fitur telah di-review dan di-merge ke `main` sesuai `WORKFLOW.md`.

---

## 4. Catatan Keterbatasan (Jujur & Transparan)

1. Audio (`GameplayAudioFeedback`) dan efek makan (`EatBurstFX`) dibuat secara prosedural agar ringan dan bebas ketergantungan aset eksternal; tim dapat menggantinya dengan `.wav`/`.ogg` di `Assets/Audio/` jika diinginkan.
2. Pengujian runtime pada Unity Play Mode penuh dan executable Windows (`.exe`) di luar Editor belum dijalankan dari lingkungan CLI; keduanya wajib diverifikasi tim sebelum menandai `TP-041` dan `TP-043` sebagai `Done`.
