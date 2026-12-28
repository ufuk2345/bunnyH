# bunnyH 1.6.2

Windows x64 için sekiz parkurlu BunnyHop oyunu. Tek oyuncu, antrenman, Ghost ve 16 kişilik yerel ağ yarışları içerir.

## Kurulum

[Sürüm dosyalarından](https://github.com/ufuk2345/bunnyH/releases/tag/v1.6.2) **bunnyH-Setup-1.6.2-x64.exe** dosyasını indirip çalıştır. Oynamak için yalnızca kurulum dosyası yeterli.

Sunucu sahibi **Sunucu Kur → LAN odası aç**, diğer oyuncular **Sunucu Bul → Bağlan** seçeneğini kullanır. Oda sahibi F6 ile yarışı başlatır. Ayrıntılar [OYNA.txt](OYNA.txt) dosyasında.

## Kaynaktan derleme

Windows x64 üzerinde .NET 9 SDK, Node.js, Inno Setup 6 ve WebP desteği gerekir.

1. v1.6.2 kaynak kodunu indir.
2. Aynı sürümün **bunnyH-BuildAssets-1.6.2.zip** dosyasını proje köküne çıkar. Örneğin `Desktop/pool.png` ve `game/tex` bulunmalı.
3. Proje kökünde PowerShell ile aşağıdaki komutları çalıştır.

```powershell
New-Item -ItemType Directory -Force Desktop/Data
./Paketle.ps1
./build/check.ps1
./build/pair.ps1
```

Kurulum dosyası Release klasöründe oluşur. Testler için UDP 47881 boş olmalı. Desktop dizini Windows oyununu içerir. Eski prototip ve hazırlık betikleri için özgün kaynaklar ayrıca gerekebilir.

## Sonraki sürüm için notlar

- Ctrl ile eğilme ve alçak geçitlerde ayağa kalkma kontrolü
- Tüm oyun komutları için değiştirilebilir klavye ve fare atamaları
- Fare tekerleğini yukarı veya aşağı çevirerek zıplama
- İleride değerlendirilecek ayrı bir oyun modu ve iki yeni harita

Bu özellikler 1.6.2 sürümüne dahil değildir.
