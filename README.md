# FP-GRAFKOM-D — Neon Pinball 3D (Unity 6 + URP)

Proyek game **3D Arcade Pinball** yang dibuat menggunakan **Unity 6 (`6000.6.8f1`)** dengan **Universal Render Pipeline (URP `17.6.0`)** sesuai seluruh spesifikasi Grafika Komputer & Kompleksitas Proyek.

## Prasyarat
- **Unity Hub** terpasang di komputer.
- **Unity Editor `6000.6.8f1`** (atau Unity 6.x yang kompatibel dengan URP).
- Koneksi internet saat **pembukaan pertama** (untuk mengunduh paket Unity di `Packages/manifest.json`).

## Cara Clone, Membuka & Menjalankan
1. Clone repository ini:
   ```bash
   git clone <URL_REPOSITORY_GITHUB>
   ```
2. Buka **Unity Hub** → klik **Add** → pilih **Add project from disk**.
3. Arahkan ke folder hasil clone repository ini.
4. Klik proyeknya untuk membuka di **Unity Editor**.
   > **Catatan Pembukaan Pertama:** Karena folder `Library/` dan cache lokal di-ignore lewat `.gitignore`, Unity akan otomatis mengunduh paket (`URP` & `uGUI`) dan membangun ulang folder `Library/` saat pertama kali dibuka (sekitar 1–3 menit). Ini sepenuhnya normal.
5. Setelah Unity Editor terbuka, buka scene `Assets/Scenes/PinballMain.unity`.
6. Tekan tombol **Play (▶)** di Unity Editor untuk langsung bermain!
7. *(Opsional / Troubleshooting)* Jika dibuka di versi Unity sedikit berbeda atau ingin membangun ulang seluruh aset, URP pipeline, & scene secara otomatis, pilih menu **`Tools > Pinball 3D > Rebuild Complete Scene & Assets`**.

## Pemetaan Spesifikasi Tugas

### 1. Persyaratan Minimum (Unsur Grafika Komputer)
- **Objek 3D**: Meja kabinet pinball 3D miring (`-10°`), bola krom 3D, flipper kiri & kanan, plunger pegas, 3 pop bumper, 2 slingshot, 3 drop target, spinner gate, dan maskot bintang 3D melayang.
- **Transformasi (Translation, Rotation, Scaling)**:
  - *Translation*: tarikan/pelepasan plunger (`PlungerController.cs`), drop target turun/naik (`DropTarget.cs`), gerakan naik-turun bintang 3D (`StarMascotIdle.anim`).
  - *Rotation*: rotasi engsel flipper (`FlipperController.cs`), putaran spinner gate (`SpinnerGate.cs`), rotasi 360° bintang 3D, dan orbit kamera (`CameraRigController.cs`).
  - *Scaling*: efek memantul elastis pada pop bumper (`PopBumper.cs`), kompresi pegas plunger, efek pulse bintang 3D, dan animasi spawn bola.
- **Kamera dan Navigasi** (`CameraRigController.cs`):
  - 4 mode kamera (`C` atau tombol UI): **Arcade 3D**, **Follow Ball**, **Top-Down**, dan **Free Orbit**.
  - Navigasi interaktif: **Klik Kanan + Drag** untuk memutar (orbit) kamera 3D, **Scroll Wheel** untuk zoom in/out.
- **Material dan Tekstur**:
  - 4 tekstur PNG (`Assets/Textures/`): `PlayfieldTex.png`, `WoodCabinetTex.png`, `BumperCapTex.png`, `MetalBrushedTex.png`.
  - 14 material URP Lit (`.mat`) dengan properti metalik, smoothness, dan emissive neon + 3 Physics Material (`BallPhysics`, `WallPhysics`, `BumperPhysics`) di `Assets/Materials/`.
- **Pencahayaan (Lighting)** (`LightingController.cs`):
  - **3 jenis pencahayaan**: *Directional Light* (bayangan lembut utama), *2 Spot Lights* (area bumper & flipper), dan *4 Point Lights* dinamis (pada tiap Pop Bumper & Bintang 3D yang menyala terang saat tersentuh bola).
  - Dapat beralih antara mode **Neon Arcade** dan **Studio Terang** (`L` atau tombol UI).
- **Animasi**:
  - Unity `AnimationClip` (`StarMascotIdle.anim`) + `AnimatorController` (`StarMascotController.controller`) pada `BonusStarMascot`.
  - Animasi prosedural pada Pop Bumper, Drop Target, Spinner Gate, dan Plunger.
- **Interaksi Pengguna (Keyboard + Mouse)**:
  - **Keyboard**: `A`/`←`/`Z` (Flipper Kiri), `D`/`→`/`/` (Flipper Kanan), `Spasi` (Plunger), `C` (Kamera), `L` (Lampu), `H`/`F1` (Bantuan), `Shift+R` / `R` (Ulang).
  - **Mouse**: Klik kiri pada layar/tombol UI (Flipper & Launch), Klik kanan + drag (Orbit kamera), Scroll Wheel (Zoom), klik tombol HUD.

### 2. Kompleksitas Proyek
- **Minimal 5 aset objek berbeda**: Tersedia **8 Prefab 3D berbeda** di `Assets/Prefabs/` (`PinballBall`, `PopBumper`, `Flipper`, `DropTarget`, `Slingshot`, `SpinnerGate`, `Plunger`, `BonusStarMascot`) ditambah struktur kabinet & backglass.
- **Minimal 2 jenis interaksi pengguna**: **Keyboard** dan **Mouse** (termasuk kontrol langsung di playfield, navigasi kamera, dan tombol UI).
- **Minimal 1 animasi objek/karakter**: `StarMascotIdle.anim` via Animator + animasi prosedural pada objek gameplay.
- **Minimal 2 jenis pencahayaan**: **3 jenis** (*Directional*, *Spot*, dan *Point Light*).
- **UI yang informatif**: Skor, Skor Tertinggi, Multiplier, Sisa Bola, Power Meter Plunger, indikator Mode Kamera & Pencahayaan, banner notifikasi kombo, dan layar Game Over.
- **Fitur bantuan / petunjuk penggunaan**: Panel modal **Petunjuk Penggunaan** lengkap berbahasa Indonesia yang dapat dibuka kapan saja dengan tombol `? Bantuan [H]` atau tombol `H` / `F1`.
