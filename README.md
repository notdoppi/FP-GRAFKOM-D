# Neon Pinball 3D — Unity 6 Project

Proyek game **3D Arcade Pinball** yang dibuat menggunakan **Unity 6 (`6000.6.8f1`)** sesuai seluruh spesifikasi Grafika Komputer & Kompleksitas Proyek.

## Cara Membuka & Menjalankan
1. Buka **Unity Hub** → klik **Add** → pilih **Add project from disk**.
2. Arahkan ke folder proyek ini (`Pinball3D_Unity`).
3. Setelah Unity Editor terbuka, buka scene `Assets/Scenes/PinballMain.unity`.
4. Tekan tombol **Play (▶)** di Unity Editor untuk langsung bermain!
5. *(Opsional)* Jika ingin membangun ulang seluruh aset & scene secara otomatis, pilih menu **`Tools > Pinball 3D > Rebuild Complete Scene & Assets`**.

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
  - 14 material (`.mat`) dengan properti metalik, smoothness, dan emissive neon + 2 Physics Material (`Assets/Materials/`).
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
