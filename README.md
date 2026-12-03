# MANUK OLENG  (versi 2.0)
Game 2D bergaya Flappy Bird bertema budaya Jawa tradisional.
Burung kartun melewati tiang berornamen batik di tengah sawah, gunung, dan rumah Joglo, diiringi musik gamelan.

- **Engine:** Unity **5.6.5f1** · **Platform:** Windows PC · **Bahasa:** Indonesia
- Tanpa package eksternal. Semua gambar dan audio dibuat sendiri (bebas lisensi).

## Cara menjalankan
1. Ekstrak ZIP, buka **Unity Hub → Add** dan pilih folder `ManukOleng`.
2. Buka dengan editor **5.6.5f1** (import pertama beberapa menit).
3. Scene `MainMenu` terbuka otomatis (atau menu **Manuk Oleng → Buka Scene MainMenu**). Tekan **Play**.
4. Build `.exe`: **File → Build Settings → Windows → Build** (kedua scene sudah terdaftar).

> Jika Anda membuka project v1 yang sama di folder lama, cukup timpa foldernya dengan versi ini.
> Data lama (skor terbaik, volume) tetap terbaca karena kunci PlayerPrefs tidak berubah.

## Kontrol
| Aksi | Tombol |
|---|---|
| Terbang | `SPASI` atau klik kiri mouse |
| Jeda / Lanjut | `P` atau `ESC` atau tombol jeda |
| Main lagi / Menu (saat Game Over) | tombol, atau `R`/`Enter` dan `ESC` |
| Tutup panel di menu | tombol Kembali atau `ESC` |

## Fitur baru di v2.0
**1. Skin karakter (6 skin) + Toko.** Menu **TOKO & KARAKTER** menampilkan semua skin, harga, status terkunci, tombol BELI / PAKAI / DIPAKAI.
Skin yang sudah dibeli bisa dipakai kapan saja; pilihan tersimpan dan langsung tampil pada burung di menu dan gameplay.

| Skin | Harga (koin) | Ciri khas |
|---|---|---|
| Blangkon | gratis | burung klasik berblangkon |
| Batik Biru | 50 | motif batik kawung + udeng |
| Petani Caping | 75 | caping anyaman bambu |
| Penari Jawa | 120 | jamang, melati, sampur |
| Merak Hijau | 150 | ekor kipas bermata biru, jambul |
| Prabu Emas | 200 | kuluk (mahkota) emas + kalung |

**2. Koin.** Koin berputar muncul acak, berbaris atau melengkung mengikuti jalur antar tiang. Total koin tersimpan permanen (PlayerPrefs) dan tampil di HUD, menu, toko, dan layar Game Over.

**3. Power-up** (muncul acak antar tiang setelah skor 2, ada ikon, aura, partikel, dan suara masing-masing):
- **Perisai** (biru): menahan satu tabrakan (tiang atau tanah); setelah pecah burung kebal ±1,3 detik.
- **Magnet** (merah, 9 detik): koin dalam radius ±4 unit tertarik ke burung. Bilah waktu tampil di HUD.
- **Slow Motion** (ungu, 6 detik): tiang, latar, dan koin melambat ke 55% secara halus; layar sedikit kebiruan dan musik melambat.

**4. Latar dinamis (halus, ±3 detik per pergantian):**
skor 0–9 **pagi** → 10–24 **siang** → 25–39 **senja** (matahari terbenam, langit jingga) → 40+ **malam** (bulan, bintang berkelip, kunang-kunang).
Langit di-crossfade, layer diberi warna (tint), tiang ikut menyesuaikan, dan musik ganti (`bgm_game` → `bgm_senja` → `bgm_malam`) dengan crossfade.

**5. Achievement (10 misi, hadiah koin otomatis + notifikasi):**
Langkah Awal (10 rintangan, +10) · Pemburu Koin (20 koin, +15) · Pemain Setia (10 permainan, +20) · Terbang Tinggi (skor 25, +25) ·
Pawang Power-up (5 power-up, +25) · Kolektor Skin (3 skin, +30) · Juragan Koin (100 koin total, +40) · Pelintas Ulung (100 rintangan, +50) ·
Jago Terbang (skor 50, +60) · Legenda Manuk (50 permainan, +80). Layar **PRESTASI** menampilkan progres tiap misi.

**6. Statistik.** Layar **STATISTIK**: skor tertinggi, total permainan, total rintangan, total koin dikumpulkan, skin terbuka (x/6), prestasi selesai (x/10), dan total power-up. Semua dari PlayerPrefs.

**7. Audio & efek visual.**
Gamelan: musik menu, musik pagi/siang, senja, dan malam; efek suara koin, power-up, perisai pecah, slow-motion, achievement, beli skin, gagal beli, ditambah efek lama.
Partikel: embusan dan bulu saat terbang, percikan saat mengambil koin/power-up, pecahan perisai, ledakan bulu + cincin kejut + kilat + getar kamera saat tabrakan.
Transisi: tirai batik meluncur antar scene, tombol menu meluncur masuk bergantian, panel muncul dengan animasi pop, tombol punya efek sorot, tekan, dan pantul (spring).

## Struktur project
```
ManukOleng/
├─ Assets/
│  ├─ Scenes/      MainMenu.unity, Gameplay.unity (masing-masing berisi objek Bootstrap)
│  ├─ Scripts/     GameController, MenuController, BirdController, PipePair, Pickup, DayNight, ParticleFx,
│  │               SaveData, SkinCatalog, Achievements, ModalPanels (Toko/Prestasi/Statistik), ToastUI, UIFactory, ...
│  ├─ Editor/      ManukOlengEditor.cs (import sprite, pengaturan project, prefab, menu bantu)
│  └─ Resources/   Sprites (65 PNG + manifest.txt) · Audio (4 musik + 11 efek, WAV) · Fonts · Prefabs
├─ ProjectSettings/ ProjectVersion.txt (5.6.5f1), EditorBuildSettings.asset
└─ Tools/          generate_art.py, generate_art_v2.py, generate_audio.py (pembuat aset, bukan bagian Unity)
```
Prefab `Bird`, `PipePair`, `Pickup` dibuat otomatis oleh editor script di `Assets/Resources/Prefabs` saat project dibuka
(atau lewat **Manuk Oleng → Buat Ulang Prefab**). Game tetap berjalan walau prefab belum ada.

## Menu bantu di editor (menu "Manuk Oleng")
Buka Scene · Buat Ulang Prefab · Reset Skor Terbaik · **Reset SEMUA Data** · **Tambah 500 Koin (uji coba)** (berguna untuk mencoba toko).

## Tuning
Semua angka ada di `Assets/Scripts/GameConfig.cs`: gravitasi, kecepatan, celah, durasi power-up, ambang skor tiap fase latar.
Harga skin: `SkinCatalog.cs`. Daftar misi dan hadiah: `Achievements.cs`.

## Status pengujian (jujur)
Project dibuat dan diperiksa **tanpa Unity** (tidak tersedia di lingkungan pembuatnya).
- Sudah dilakukan: seluruh script (runtime dan Editor) dikompilasi dengan `mcs` terhadap stub API Unity tanpa error, tanpa fitur C# di atas versi 4;
  semua gambar dan audio dibuat dan diperiksa (gambar secara visual, audio lewat durasi/amplitudo); komposisi tampilan keempat fase latar disimulasikan.
- **Belum dilakukan:** membuka dan memainkan project di Unity 5.6.5f1. Karena itu import aset, tata letak UI nyata, keseimbangan permainan
  (frekuensi koin/power-up, tingkat kesulitan), dan kualitas suara belum terverifikasi. Mohon laporkan pesan error di Console atau hal yang janggal.

## Pemecahan masalah
- **Sprite tampak buram:** pilih PNG di `Resources/Sprites` → klik kanan → *Reimport*.
- **Prefab belum muncul:** menu **Manuk Oleng → Buat Ulang Prefab**.
- **Tidak ada suara:** cek slider di Pengaturan dan pastikan Game view tidak *Mute Audio*.
- **Ingin mulai dari nol:** menu **Manuk Oleng → Reset SEMUA Data**.

## Lisensi
- Gambar dan audio: dibuat dengan skrip di `Tools/` untuk project ini, bebas dipakai.
- Font **Fredoka One** (Milena Brandão), SIL Open Font License 1.1 (`Assets/Resources/Fonts/FredokaOne-OFL.txt`).
