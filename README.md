# Lone Tiger

Game tank 2D dibuat dengan Unity, lengkap dengan musuh, checkpoint, timer speedrun, dan leaderboard.

## Main langsung (Windows 64-bit)
1. Unduh [`Rilis/LoneTiger-Windows.zip`](Rilis/LoneTiger-Windows.zip) (tombol **Download raw file** di GitHub).
2. Ekstrak semua isinya.
3. Jalankan `LoneTiger.exe`.

## Kebutuhan
- Unity **6000.6.7f1**
- Universal Render Pipeline dan Input System (terpasang otomatis dari `Packages/manifest.json`)

## Cara menjalankan
1. Clone repo ini.
2. Unity Hub > **Add** > pilih folder proyek.
3. Buka `Assets/Scenes/Demo 2.unity` (scene pertama di Build Settings), lalu tekan **Play**.

## Kontrol
| Aksi | Tombol |
|---|---|
| Maju / mundur | W / S |
| Belok kiri / kanan | A / D |
| Bidik | Mouse |
| Tembak | Klik kiri |
| Pause / lanjut | Esc |
| Ulangi level (saat pause) | R |
| Menyerah | K |
| Hapus data checkpoint | Q |

## Urutan scene di Build Settings
1. `Demo 2`
2. `SampleScene`
3. `Level 2`
4. `Level 3`
5. `Level 4`

## Struktur folder
| Folder | Isi |
|---|---|
| `Assets/Scripts/Runtime/Player` | Tank pemain, musuh, peluru, health, audio |
| `Assets/Scripts/Runtime/UI` | Pause, timer, leaderboard, volume |
| `Assets/Scripts/Runtime/Utils` | Checkpoint, perpindahan scene, finish |
| `Assets/Scripts/Runtime/Data` | Data leaderboard |
| `Assets/Scenes` | Level |
| `Assets/Art`, `Assets/Audio`, `Assets/Prefabs` | Aset game |
| `Assets/ThirdParty` | Aset pihak ketiga |

## Penyimpanan
Checkpoint, volume, dan leaderboard disimpan lokal dengan `PlayerPrefs`.

## Membuat versi yang bisa dijalankan (Windows)
Di Unity, pilih menu **Tools > Bangun Lone Tiger (Windows)**. Hasilnya `Rilis/LoneTiger-Windows.zip`. Ekstrak, lalu jalankan `LoneTiger.exe`.
