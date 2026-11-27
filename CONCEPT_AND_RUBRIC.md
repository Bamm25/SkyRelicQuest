# Sky Relic Quest — Konsep Game & Pemetaan Ketentuan Praktikum IFA-605

Dokumen ini merangkum konsep game 3D **Sky Relic Quest** serta pemetaan lengkap terhadap seluruh ketentuan **Modul Praktikum Pemrograman Grafika (IFA-605 — Informatika UWKS 2025)** dari Pendahuluan hingga Modul 6.

---

## 1. Konsep & Alur Cerita Game (Pendahuluan — Ketentuan 1)

- **Judul Game:** Sky Relic Quest
- **Genre:** 3D Stylized Island Adventure / Platformer
- **Alur Cerita:**
  Seorang penjelajah langit (*Sky Explorer*) terdampar di gugusan pulau melayang di atas samudra biru (*Pulau Siang*, *Kepulauan Senja*, hingga *Benteng Langit Malam*). Untuk bisa pulang melalui gerbang portal kuno di puncak tiap pulau, pemain harus mengumpulkan seluruh **Relic Crystal** yang tersebar sambil menghindari **Guardian Drone**, rintangan gerak (**Path Obstacle**), dan jurang laut, serta menyelaraskan **Totem Kuno** interaktif untuk skor bonus dan jembatan rahasia.
- **Tujuan Utama Pemain:** Mengumpulkan seluruh target Relic di setiap level untuk membuka segel **Finish Portal**, lalu memasuki portal hingga menaklukkan **Level 01 → Level 02 → Level 03**.
- **Tantangan yang Dihadapi:**
  - Guardian Drone berpatroli dengan pola gerak berbeda (bolak-balik *Ping-Pong*, melingkar *Cos/Sin*, dan *Zig-Zag* berbatas).
  - Jembatan & platform bergerak (**Path Obstacle**), rintangan sapuan (*Sweeping Barrier*), serta celah antar pulau di atas laut.
  - Tingkat kerumitan platform, kecepatan musuh/rintangan, jumlah Relic, dan visibilitas malam meningkat bertahap di setiap level.
- **Kondisi Menang (*Victory*):** Mengumpulkan semua target Relic di Level 01, Level 02, dan Level 03 lalu memasuki **Finish Portal** terakhir di Level 03.
- **Kondisi Kalah (*Game Over*):** Pemain memiliki **3 HP (nyawa)**. Menabrak Guardian/Hazard atau jatuh ke laut mengurangi 1 HP dan skor; jika HP mencapai `0`, muncul layar **Game Over** dengan opsi **Retry Level** atau **Main Menu**.

---

## 2. Kontrol Permainan

| Input | Aksi |
|---|---|
| **`W A S D`** / **Tombol Panah** | Menggerakkan karakter (relatif terhadap arah kamera) |
| **`Space`** | Melompat (*Jump* + efek suara & partikel debu) |
| **`C`** (atau tombol HUD `KAMERA [C]`) | Ganti 3 mode kamera: *Orbit* → *Ikuti Otomatis* → *Tinjauan Pulau* |
| **Tahan Klik Kanan Mouse** (atau `Tab` lock) | Memutar sudut pandang kamera *Orbit* |
| **Scroll Mouse** | Zoom in / zoom out kamera |
| **Klik Kiri / Klik Kanan pada Totem 3D** | Memutar model **TotemPuzzle** (sumbu Y / sumbu X) untuk membuka bonus **+150 Skor** & jembatan tambahan |
| **`Esc`** (atau tombol `JEDA [ESC]`) | Membuka menu Jeda (*Pause*) & Pengaturan Volume Audio |

---

## 3. Pemetaan Lengkap Ketentuan Modul Praktikum IFA-605

| Ketentuan Modul | Implementasi di **Sky Relic Quest** | File / Aset Terkait |
|---|---|---|
| **Minimal 5 Jenis Objek 3D** (Pendahuluan Hal. v) | Tersedia **7+ jenis objek 3D**: (1) Karakter Utama Explorer ber-rig, (2) NPC Pemandu Ramah, (3) Musuh Guardian Drone, (4) Rintangan Path Obstacle & Sweeping Barrier, (5) Item Interaktif (Relic Crystal, Totem Puzzle, Finish Portal), (6) Lingkungan Pulau/Jembatan, (7) Dekorasi (Pine Tree & Boulder Rock). | `Assets/Prefabs/*.prefab`, `Assets/Models/*.obj` |
| **Minimal 2 NPC dengan Pola Gerakan Berbeda** (Pendahuluan Hal. v) | Terdapat **Friendly Guide NPC** (orbit melingkar `Cos/Sin`) serta **3 varian Enemy Guardian** dengan pola berbeda: **Ping-Pong**, **Circular**, dan **Zig-Zag berbatas** di tiap level. | `Assets/Scripts/Obstacles/SelfMoveObstacle.cs`, `GuardianPingPong.prefab`, `GuardianCircular.prefab`, `GuardianZigZag.prefab`, `FriendlyGuideNpc.prefab` |
| **Modul 1: Movement Object** (Hal. 1–15) | Pergerakan keyboard WASD/Panah + Space (`PlayerMovement.cs`), rotasi objek dengan klik kiri/kanan mouse (`RotateOnClickTotem.cs`), serta gerak otomatis kanan-kiri (`PingPong`), melingkar (`Cos/Sin`), dan zig-zag dengan pantulan batas (`ZigZagBounded`). | `PlayerMovement.cs`, `RotateOnClickTotem.cs`, `SelfMoveObstacle.cs` |
| **Modul 2: Collider & Rigidbodies** (Hal. 16–25) | Player memakai **Rigidbody** (`useGravity = true`, `FreezeRotation X/Y/Z`) + `CapsuleCollider` + Tag `Player`; Relic memakai Tag `Coin` + `SphereCollider (Is Trigger)` + `OnTriggerEnter` (`Destroy`, tambah skor & SFX); Enemy/Hazard memicu `OnCollisionEnter`/`OnTriggerEnter` untuk knockback & pengurangan HP/skor. | `PlayerMovement.cs`, `ItemCollector.cs`, `PlayerHealth.cs`, `Relic.prefab` |
| **Modul 3: Path Obstacle & Camera Movement** (Hal. 26–32) | Platform bergerak & penghalang menyapu berbasis waypoint (`PathObstacle.cs` dengan carry platform di `FixedUpdate`), plus **3 mode kamera** dalam satu `CameraController.cs`: *Static Overview*, *Smooth Auto-Follow* (`SmoothDamp`), dan *Orbit Follow* (rotasi mouse + zoom scroll). | `PathObstacle.cs`, `CameraController.cs`, `MovingPlatform.prefab` |
| **Modul 4: Import Models & Texture** (Hal. 33–38) | **10 model 3D eksternal (`.obj`)** (`ExplorerTorso`, `ExplorerHead`, `ExplorerBackpack`, `ExplorerLimb`, `GuardianDrone`, `RelicCrystal`, `TotemPuzzle`, `PortalArch`, `PineTree`, `BoulderRock`) + **6 tekstur 2D (`.png`)** (`Tex_Water`, `Tex_Grass`, `Tex_Stone`, `Tex_Wood`, `Tex_Metal`, `Tex_Crystal`) diterapkan lewat URP Material; model impor **TotemPuzzle** interaktif saat diklik mouse & **Player** dikontrol pemain. | `Assets/Models/*.obj`, `Assets/Textures/*.png`, `Assets/Materials/*.mat`, `RotateOnClickTotem.cs` |
| **Modul 5: Sound & Music** (Hal. 39–49) | **2 BGM** (`BGM_SkyIsland.wav` & `BGM_SunsetVault.wav`) dengan `Play On Awake`, `Loop`, dan **Fade In/Out** saat ganti level (`AudioManager.cs`); **9 SFX** (`SFX_Jump`, `SFX_CoinCollect`, `SFX_Footstep`, `SFX_HitDamage`, `SFX_RotateClick`, `SFX_PortalUnlock`, `SFX_Victory`, `SFX_GameOver`, `SFX_UIClick`) dengan `Play On Awake` mati; serta **Slider Volume Music/SFX & Mute Toggle** di Main Menu dan Pause Menu. | `Assets/Audio/*.wav`, `AudioManager.cs`, `MainMenuController.cs`, `GameHUDController.cs` |
| **Modul 6: Level** (Hal. 50–58) | **4 Scene** terdaftar berurutan di Build Settings (`0: MainMenu`, `1: Level01`, `2: Level02`, `3: Level03`) dengan peta pulau bercabang (pulau utama diperlebar + pulau sayap kiri/kanan) dan progresi kesulitan bertahap (**8 → 10 → 12 Relic**, 4–5 pulau per level, penambahan rintangan & pola musuh), tema **Lighting & Skybox** berbeda (Siang → Senja → Malam), sistem pembukaan gerbang **`FinishPortal` (`Is Trigger` + `SceneManager.LoadScene`)**, dan layar Victory. | `Assets/Scenes/*.unity`, `FinishPortal.cs`, `GameManager.cs`, `Assets/Settings/Volumes/*.asset` |
| **Rigging & Animasi** (Hal. iv & vi) | Karakter Player memiliki hierarki rig tulang (`RigRoot/Pelvis -> Torso, Head, Backpack, LeftArm, RightArm, LeftLeg, RightLeg`) dengan **Animator Controller** (`PlayerAnimator.controller`: `Idle`, `Walk`, `Jump`, `Interact`) dan NPC Drone memiliki `DroneAnimator.controller` (`Drone_Hover`). | `Assets/Animations/*.anim`, `Assets/Animations/*.controller`, `Player.prefab` |

---

## 4. Panduan Demo Singkat untuk Asistensi Praktikum

1. Buka project di Unity Editor, lalu buka scene **`Assets/Scenes/MainMenu.unity`** dan tekan **Play** (atau jalankan file build **`Builds/SkyRelicQuest/SkyRelicQuest.exe`**).
2. Tunjukkan fitur **Menu Utama**: diorama 3D berputar, musik BGM otomatis, buka **Kontrol & Cerita**, coba geser slider **Musik/Suara** dan **Bisukan**.
3. Klik **Mulai Petualangan** untuk masuk ke **`Level01` (Pulau Siang)**:
   - Tunjukkan gerak karakter (`WASD` + `Space`) dan **Animator** berjalan/melompat di jendela Inspector/Animator.
   - Tekan **`C`** beberapa kali untuk mendemonstrasikan 3 mode kamera (*Orbit* + drag kanan & scroll zoom, *Ikuti Otomatis*, *Tinjauan Pulau*).
   - Dekati & **klik kiri/kanan** pada **TotemPuzzle** di pulau kedua untuk memutarnya hingga menyala hijau dan membuka jembatan bonus (+150 skor).
   - Tunjukkan **NPC ramah**, **Guardian Drone**, **Moving Platform (Path Obstacle)**, eksplorasi pulau sayap kiri/kanan, dan ambil seluruh target Relic (8 Relic di Level 01) hingga **Finish Portal** berubah menjadi biru cyan terbuka.
4. Masuki portal menuju **`Level02` (Kepulauan Senja)** (tunjukkan perubahan lighting senja, BGM fade transition, rintangan `SweepingBarrier`, dan musuh `GuardianZigZag`), lalu lanjut ke **`Level03` (Benteng Langit Malam)** hingga muncul layar **Menang! Misi Selesai** (atau sentuh musuh hingga nyawa habis untuk mendemonstrasikan layar **Permainan Berakhir & Coba Lagi**).
