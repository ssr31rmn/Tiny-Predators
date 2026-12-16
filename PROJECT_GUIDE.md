# Tiny Predators — Project and Handoff Guide

> Panduan onboarding dan handoff untuk melanjutkan proyek. Dokumen ini
> merupakan snapshot pada 2026-12-07; selalu periksa repository dan Unity
> Editor sebelum mulai karena status branch, file lokal, dan task dapat
> berubah.

## 1. Pengenalan Proyek

**Tiny Predators** adalah game single-player 2D Arcade Survival bertema
bawah laut untuk Windows. Pemain mengendalikan ikan menggunakan WASD,
memangsa ikan yang lebih kecil untuk mendapat skor dan tumbuh, serta
menghindari ikan yang lebih besar.

Mode permainan:

- **Objective Mode:** menang saat target pertumbuhan tercapai; kalah jika
  Player mati lebih dulu.
- **Endless Mode:** bertahan hidup dan mengumpulkan skor; sesi berakhir
  ketika Player mati.

### Teknologi dan konfigurasi aktual

- Unity **6000.6.0f1**, template Universal 2D, C#.
- VS Code untuk mengedit kode; Git/GitHub untuk kolaborasi.
- Package penting: Input System **1.20.0**, UGUI **2.6.0**.
- Scene awal: `Assets/Scenes/MainMenu.unity`; Objective Mode memuat
  `Level-1`, sedangkan Endless Mode memuat `Level-2`.
- Dokumen acuan utama: `PRD.md`, `TASKS.md`, `WORKFLOW.md`, dan
  `AI-CONTEXT.md`. `TASKS.md` memuat tujuan, dependensi, panduan, dan
  acceptance criteria tiap task; gunakan sebagai sumber kriteria utama.

### Alur teknis yang sudah tersedia

`SampleScene` memuat Player, arena dan spawner ikan, serta GameManager
dengan controller mode dan UI. Alur umumnya:

1. Scene dimulai pada state `MainMenu`; pilih Objective atau Endless.
2. Sesi masuk ke `Playing`; HUD menampilkan skor dan pertumbuhan.
3. Objective menang saat level pertumbuhan maksimum yang dikonfigurasi
   tercapai. Nilai saat ini level 5, tetapi gunakan konfigurasi aktual,
   bukan angka hard-code.
4. Kematian Player menampilkan Game Over; kedua layar akhir menyediakan
   Restart dan Main Menu.
5. Main Menu dan state terminal menghentikan simulasi gameplay.

**Catatan input:** konfigurasi aktual `activeInputHandler: 2` mengaktifkan
Input Manager lama dan Input System baru. Player/GameManager masih
menggunakan `UnityEngine.Input`; UI memakai `InputSystemUIInputModule`.
Baseline di `TASKS.md` menyebut Input Manager lama saja, jadi dokumentasi
tersebut perlu diselaraskan setelah keputusan tim—jangan mengubah
konfigurasi input tanpa menguji kedua jalur.

## 2. Status Proyek dan Handoff Saat Ini

Per 2026-12-07, **TP-001 sampai TP-028 berstatus Done** di `TASKS.md`.
Task berikutnya adalah **TP-029 — Membuat arena dan batas lingkungan**.
TP-030 sampai TP-043 belum dimulai dan merupakan pekerjaan roadmap yang
direncanakan, bukan kegagalan implementasi.

Checkpoint yang disepakati:

- Perubahan TP-022–TP-028 masih perlu di-push manual pada branch
  `feature-game-flow` sebelum mulai TP-029.
- Setelah push, buat branch fitur baru untuk pekerjaan arena. Jika
  perubahan game-flow sudah di-merge ke `main`, mulai dari `origin/main`;
  jika belum dan pekerjaan memang akan bertumpuk di atasnya, mulai dari
  `origin/feature-game-flow`.
- Pada snapshot ini, `feature-game-flow` adalah branch lokal tanpa
  upstream dan working tree memiliki perubahan TP-022–TP-028. Hash
  terakhir yang tercatat `5687544`; verifikasi dengan `git status` dan
  `git branch -vv` sebelum bertindak.

File lokal yang terkait checkpoint tersebut mencakup Scene, `PlayerGrowth`,
GameManager/mode controllers/HUD/menu/end screen beserta `.meta`,
`TASKS.md`, dan dua file `ProjectSettings`. Jangan menganggap perubahan
telah tersimpan ke GitHub sebelum push diverifikasi.

Perubahan Settings yang telah ditinjau:

- `ProjectSettings.asset`: `activeInputHandler` berubah dari `0` menjadi
  `2` agar API input lama dan UI Input System dapat berjalan bersama.
- `TimeManager.asset`: format serialisasi Fixed Timestep berubah dari
  `0.02` menjadi format rasional Unity; nilai efektifnya sekitar
  `0.019999993` detik. Pastikan tampilan Inspector tetap sekitar `0.02`.
- Jangan membuang perubahan tersebut secara otomatis. Sertakan setelah
  memeriksa diff dan memastikan keduanya sesuai konfigurasi yang diuji.

Repository belum memiliki `README.md`; dokumentasi README dan materi
pengumpulan termasuk TP-042.

## 3. Peta Task TP-001 sampai TP-043

Rincian dan acceptance criteria tetap berada di `TASKS.md`. Ringkasan ini
dipakai untuk orientasi dan status; jangan menggantikan pemeriksaan task
aslinya.

| Task | Fokus | Status pada snapshot |
|---|---|---|
| TP-001 | Verifikasi dan konfigurasi dasar proyek | Done |
| TP-002 | Struktur folder proyek | Done |
| TP-003 | Git dan GitHub | Done |
| TP-004 | Workflow kolaborasi dan penggunaan AI | Done |
| TP-005 | Player GameObject dan komponen dasar | Done |
| TP-006 | Player movement | Done |
| TP-007 | Arah hadap Player | Done |
| TP-008 | Batas gerak Player | Done |
| TP-009 | Struktur dasar Fish | Done |
| TP-010 | Prefab Small Fish, Medium Fish, dan Predator | Done |
| TP-011 | Ukuran gameplay dan aturan kategori ikan | Done |
| TP-012 | Gerakan dasar ikan | Done |
| TP-013 | Deteksi interaksi makan | Done |
| TP-014 | Proses ikan dimakan | Done |
| TP-015 | Pertumbuhan Player | Done |
| TP-016 | Skor | Done |
| TP-017 | Kondisi Player dimangsa | Done |
| TP-018 | AI Small Fish: wander dan flee | Done |
| TP-019 | AI Medium Fish: wander dan chase | Done |
| TP-020 | AI Predator: patrol/wander dan chase Player | Done |
| TP-021 | Fish Spawner | Done |
| TP-022 | Game Manager | Done |
| TP-023 | Objective Mode | Done |
| TP-024 | Endless Mode | Done |
| TP-025 | Pause, resume, dan restart | Done |
| TP-026 | HUD gameplay | Done |
| TP-027 | Main Menu dan pemilihan mode | Done |
| TP-028 | Layar Victory dan Game Over | Done |
| TP-029 | Arena dan batas lingkungan — **task selanjutnya** | Not Started |
| TP-030 | Integrasi aset visual dan animasi dasar | Not Started |
| TP-031 | Integrasi seluruh sistem gameplay | Not Started |
| TP-032 | Pengujian aturan makan dan pertumbuhan | Not Started |
| TP-033 | Pengujian AI dan spawning | Not Started |
| TP-034 | Pengujian dua mode dan UI | Not Started |
| TP-035 | Pengujian integrasi, bug fixing, dan regresi | Not Started |
| TP-036 | Balancing gameplay | Not Started |
| TP-037 | Audio dan efek visual dasar | Not Started |
| TP-038 | Optimasi performa dasar | Not Started |
| TP-039 | Opsional: Boids/perilaku ikan tambahan | Not Started |
| TP-040 | Persiapan Build Settings | Not Started |
| TP-041 | Membuat dan menguji Windows Build | Not Started |
| TP-042 | Dokumentasi dan penyiapan pengumpulan | Not Started |
| TP-043 | Final review dan penutupan proyek | Not Started |

## 4. Cara Mengerjakan Setiap Task

Ikuti prosedur ini untuk setiap task, termasuk task pengujian dan
dokumentasi:

1. **Baca task di `TASKS.md`.** Pahami tujuan, dependensi, prioritas,
   panduan, pengujian manual, dan acceptance criteria.
2. **Periksa kondisi awal.** Jalankan `git status -sb`; pastikan branch
   benar dan tidak ada perubahan milik orang lain yang akan tertimpa.
   Baca kode, Scene, Prefab, Inspector, serta `.meta` terkait.
3. **Siapkan branch fitur.** Jangan bekerja langsung di `main`. Ikuti
   branch/handoff yang disepakati dan ambil perubahan terbaru yang relevan.
4. **Batasi lingkup perubahan.** Pertahankan arsitektur, nama, format, dan
   pola proyek; koordinasikan perubahan `SampleScene`, Prefab, atau
   `ProjectSettings` agar tidak berbenturan.
5. **Implementasikan acceptance criteria, bukan hanya daftar kode.**
   Jangan menandai Done hanya karena script sudah dibuat.
6. **Validasi sesuai perubahan.** Jalankan build dari root:

   ```powershell
   dotnet build Assembly-CSharp.csproj --no-restore
   git diff --check
   ```

   Untuk perubahan Unity, tunggu kompilasi selesai, cek Console, buka
   Scene terkait, jalankan Play Mode, dan uji alur normal serta kondisi
   tepi. Catat bila suatu tes belum dapat dilakukan.
7. **Tinjau perubahan.** Periksa `git diff`, file baru, referensi Scene,
   nilai Inspector, serta semua `.meta`. Jangan commit `Library`, `Temp`,
   `Logs`, `Obj`, atau hasil build lokal.
8. **Perbarui task status dan catatan uji.** Gunakan `In Progress`,
   `Blocked`, atau `Done` sesuai hasil. `Done` berarti acceptance
   criteria diuji dan tidak ada error baru yang belum ditangani.
9. **Commit, push, dan minta review** sesuai checkpoint di bawah. Setelah
   integrasi, sinkronkan branch dan uji proyek kembali.

Jika task terhalang dependensi, catat blocker dan jangan menandai Done.
Jangan mengarang hasil tes atau menganggap koneksi MCP berarti gameplay
sudah diuji.

## 5. Milestone dan Checkpoint Push

Workflow proyek meminta integrasi bertahap dan push branch setelah
perubahan yang selesai. Selain push per task/fitur yang sudah diuji,
gunakan checkpoint berikut sebagai gerbang wajib:

| Push setelah | Sasaran checkpoint |
|---|---|
| TP-008 | Fondasi Player dan kontrol |
| TP-017 | Core gameplay: makan, pertumbuhan, skor, kematian |
| TP-021 | AI ikan dan spawning |
| TP-025 | Game Manager, mode, pause/restart |
| **TP-028 — checkpoint saat ini** | Main Menu, HUD, Victory/Game Over; push `feature-game-flow` sebelum TP-029 |
| TP-030 | Arena dan aset/animasi dasar |
| TP-035 | Integrasi sistem dan regresi awal |
| TP-039 | Balancing/polish; kerjakan TP-039 hanya jika fitur wajib stabil |
| TP-043 | Build, dokumentasi, final review dan penyerahan |

Checkpoint TP-028 saat ini telah diuji dan siap untuk push manual sesuai
prosedur tim. Untuk setiap checkpoint:

1. Pastikan Scene tersimpan, Play Mode berhenti, Console bersih, dan task
   pada checkpoint tercatat Done.
2. Periksa perubahan yang tepat untuk diikutkan:

   ```powershell
   git status -sb
   git diff --check
   git diff
   ```

3. Stage hanya file pekerjaan yang memang terkait, termasuk `.meta`,
   Scene, Prefab, dan konfigurasi yang sudah ditinjau. Periksa staging:

   ```powershell
   git diff --cached --check
   git diff --cached --stat
   git diff --cached
   ```

4. Commit dengan pesan spesifik, misalnya
   `feat: complete game flow and end screens`, lalu push branch.
   Untuk branch lokal tanpa upstream pada snapshot ini:

   ```powershell
   git push -u origin feature-game-flow
   ```

5. Buat Pull Request dan lakukan review sesuai `WORKFLOW.md`. Sebelum
   branch berikutnya, tentukan apakah ia dibuat dari `origin/main` yang
   sudah menerima PR atau dari branch checkpoint yang sengaja belum
   di-merge.

Jangan menumpuk banyak milestone lokal tanpa push. Push bukan pengganti
review, merge, atau pengujian regresi.

## 6. Panduan Khusus TP-029 dan Task Berikutnya

### TP-029 — Arena dan batas lingkungan

- Periksa arena, background, `ArenaBounds`, collider, kamera, dan titik
  spawn yang sudah ada sebelum mengubahnya; task ini tidak berarti arena
  harus dibuat ulang.
- Pastikan Player dan ikan tetap berada di area bermain dan seluruh objek
  gameplay terlihat.
- Uji setiap sisi arena serta spawn ikan di Play Mode.
- Simpan Scene; cek diff supaya perubahan Scene tidak memuat edit
  sementara yang tidak disengaja.

### TP-030 sampai TP-035 — Aset, integrasi, dan pengujian

- Catat sumber/lisensi aset dan sertakan file `.meta`.
- Integrasikan satu sistem pada satu waktu. Uji makan, pertumbuhan,
  spawning, kematian Player, kedua mode, dan state UI.
- TP-032–034 adalah validasi perilaku; jangan mengganti logika gameplay
  untuk membuat tes lewat tanpa menyetujui perubahan desain.
- TP-035 menjadi gerbang regresi sebelum masuk polish.

### TP-036 sampai TP-039 — Balancing dan polish

- Ubah nilai gameplay melalui konfigurasi yang memang dimaksudkan untuk
  balancing; catat nilai yang berubah dan dampaknya.
- Jaga prioritas P0/P1; Boids atau perilaku tambahan TP-039 bersifat
  opsional dan tidak boleh menunda fitur wajib atau tes.
- Ukur performa sebelum menambah optimasi yang kompleks.

### TP-040 sampai TP-043 — Build dan penyerahan

- Periksa scene/build settings, target Windows, dan konfigurasi build.
- Jalankan Windows Build dan uji executable di luar Unity Editor.
- Lengkapi README, instruksi menjalankan game, sumber/lisensi aset, dan
  materi demo/pengumpulan.
- Lakukan final review untuk task, error, aset, repository, dan pengalaman
  bermain; push checkpoint terakhir setelah build teruji.

## 7. Unity, Scene, dan Kolaborasi

- Gunakan Unity **6000.6.0f1** dan package yang sudah dipin di
  `Packages/manifest.json`.
- Pertahankan Unity Asset Serialization `Force Text` dan `Visible Meta
  Files`; jangan menghapus atau membuat ulang `.meta` tanpa alasan.
- Hindari dua orang mengedit Scene/Prefab yang sama bersamaan. Koordinasi
  perubahan file project-wide seperti `ProjectSettings`.
- Jangan mengubah sistem input, versi Unity/package, fisika, atau build
  settings secara global tanpa pemeriksaan dan persetujuan tim.
- Ikuti aturan gameplay: ukuran ditentukan oleh data gameplay, bukan
  skala sprite; Objective menang berdasarkan pertumbuhan; Endless selesai
  saat Player mati.
- Pisahkan tanggung jawab: UI menampilkan data dan mengirim aksi, bukan
  menjadi sumber aturan gameplay. Bersihkan event subscription dan
  lifecycle komponen.
- Perubahan visual/aset harus memiliki lisensi/sumber yang jelas.

## 8. Rekomendasi Tambahan untuk Tim

1. **Tetapkan satu sumber status.** Perbarui `TASKS.md` setelah uji,
   bukan berdasarkan asumsi atau tanggal branch.
2. **Catat keputusan desain.** Simpan keputusan final tentang input,
   balancing, target Objective, resolusi, dan aset dalam dokumen yang
   disepakati; jangan membiarkan baseline yang kedaluwarsa membingungkan
   anggota baru.
3. **Tambahkan README pada TP-042.** Sertakan versi Unity, cara membuka
   Scene, kontrol, mode, cara menjalankan build, dan atribusi aset.
4. **Lakukan review kecil dan rutin.** Tinjau diff Scene/Prefab dan
   ProjectSettings khususnya, lalu integrasikan sebelum pekerjaan
   paralel menumpuk.
5. **Simpan hasil tes yang dapat diulang.** Untuk setiap task catat
   resolusi, langkah reproduksi, hasil yang diharapkan, dan hasil aktual.
6. **Buat backup lewat Git sebelum perubahan besar.** Jangan gunakan
   reset/checkout destruktif untuk menghapus perubahan yang belum
   diidentifikasi pemiliknya.
7. **Tunda fitur opsional.** Prioritaskan core gameplay, pengujian, dan
   Windows Build sebelum polish yang tidak termasuk must-have.

## 9. Prompt Onboarding untuk AI

Salin prompt berikut ke AI yang akan membantu pengerjaan. Prompt ini
berlaku lintas AI; status task dan kondisi repository harus selalu
diverifikasi langsung.

```text
Kamu adalah AI engineering partner untuk proyek Unity Tiny Predators.
Bantu saya melanjutkan proyek dengan perubahan yang terfokus, aman, dan
teruji. Saya atau rekan saya dapat memakai AI lain juga, jadi jangan
mengasumsikan perubahan lokal hanya berasal dari kamu.

Konteks awal (snapshot, bukan fakta permanen):
- Proyek adalah game 2D Arcade Survival bawah laut, single-player,
  menggunakan Unity 6000.6.0f1 dan C#.
- Pada snapshot panduan ini, TP-001 sampai TP-028 tercatat Done dan
  TP-029 (arena dan batas lingkungan) adalah task berikutnya.
- Perubahan TP-022 sampai TP-028 sebelumnya belum di-push dan perlu
  dipertahankan, termasuk file Scene, scripts, .meta, TASKS.md, serta
  ProjectSettings.asset dan TimeManager.asset.
- Saya menangani push dan perpindahan branch secara manual. Jangan
  commit, push, membuat branch, atau berpindah branch tanpa permintaan
  eksplisit.

Sebelum mengedit:
1. Periksa branch dan seluruh working tree, termasuk perubahan staged,
   unstaged, dan untracked. Jangan membuang, menimpa, me-reset, atau
   menganggap perubahan itu milikmu.
2. Baca PROJECT_GUIDE.md, TASKS.md, WORKFLOW.md, AI-CONTEXT.md, dan
   bagian PRD.md yang relevan. TASKS.md adalah sumber acceptance criteria;
   kode, Scene, Prefab, dan konfigurasi aktual harus diperiksa karena
   dokumentasi dapat tertinggal.
3. Tentukan task berikutnya dari status repo saat ini; jangan berasumsi
   task berikutnya masih TP-029. Periksa dependensi dan branch terlebih
   dahulu.
4. Jika ada perubahan yang tidak jelas pemiliknya, branch belum sesuai,
   pekerjaan AI lain berpotensi bertabrakan, atau task tidak aman
   dilanjutkan, berhenti sebelum mengedit dan laporkan blocker secara
   spesifik. Jika kondisi aman dan task jelas, kerjakan task itu saja.

Aturan implementasi:
- Buat perubahan sekecil mungkin yang memenuhi acceptance criteria.
  Ikuti pola dan arsitektur proyek; jangan menambah lingkup atau
  memperbaiki masalah lama yang tidak terkait.
- Jangan mengubah sistem input, versi Unity/package, ProjectSettings,
  Scene, atau Prefab secara luas tanpa alasan dan pemeriksaan.
- Pertahankan .meta dan referensi aset Unity. Jangan menghapus perubahan
  atau file yang tidak kamu buat.
- Jangan menandai task Done atau mengklaim pengujian yang tidak benar-benar
  dilakukan. Jika Unity Editor/Play Mode tidak tersedia, nyatakan jelas.
- Jangan mengirim source code, kredensial, atau data sensitif ke layanan
  eksternal yang tidak disetujui. Jangan menambah rahasia ke repository.

Validasi dan pelaporan:
- Jalankan pemeriksaan yang sesuai, sekurang-kurangnya git diff --check
  dan dotnet build Assembly-CSharp.csproj --no-restore bila lingkungan
  mendukungnya.
- Untuk perubahan Unity, periksa kompilasi dan Console; uji Play Mode
  sesuai acceptance criteria jika memungkinkan. Laporkan tes yang lulus,
  gagal, atau belum dijalankan secara terpisah.
- Tinjau diff akhir, termasuk file baru dan .meta. Perbarui status
  TASKS.md hanya setelah kriteria task benar-benar diverifikasi.
- Di akhir, rangkum task, perubahan/file, bukti validasi, risiko atau
  blocker, serta checkpoint push/branch berikutnya. Jangan commit atau
  push; serahkan checkpoint itu kepada saya untuk ditangani manual.
```

---

**Dokumen terkait:** `PRD.md` (kebutuhan produk), `TASKS.md` (task dan
acceptance criteria), `WORKFLOW.md` (Git, tim, dan jadwal),
`AI-CONTEXT.md` (konteks teknis dan batasan).
