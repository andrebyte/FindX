<p align="center">
  <img src="assets/brand/banner.png" alt="FindX — Hızlı. Basit. Her Şeyi Bul." width="860" />
</p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/lisans-MIT-3478F6?style=flat-square&labelColor=151A22" alt="Lisans: MIT" /></a>
  <img src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-3478F6?style=flat-square&labelColor=151A22" alt="Platform: Windows 10 | 11" />
  <img src="https://img.shields.io/badge/native-C%23%20%C2%B7%20WPF-3478F6?style=flat-square&labelColor=151A22" alt="Native: C# · .NET Framework · WPF" />
</p>

<p align="center">
  <a href="README.md">English</a> · <strong>Türkçe</strong>
</p>

**FindX**, Windows için hızlı ve sade bir dosya arama uygulamasıdır. Birkaç harf yazman yeterli: dosyaları ada, uzantıya, klasöre, boyuta veya değiştirilme tarihine göre Windows Search'ü beklemeden bulur.

Sürücülerini bir kez tarar, indeksi bellekte tutar ve sen yazarken bu indeks üzerinde arar. Yeni eklenen, yeniden adlandırılan veya silinen dosyalar gerçek zamanlı olarak takip edilir. Tek uygulama vardır: kurulum gerektirmeyen, indirilecek çalışma zamanı olmayan native C# / WPF uygulaması **`FindX.exe`**.

> **Hızlı. Basit. Her Şeyi Bul.**

<p align="center">
  <img src="assets/screenshots/native-search.png" alt="FindX'te *.pdf arama sonuçları" width="860" />
</p>

## Özellikler

- **Yazdıkça anında arama** — sorgular bellekteki indeks üzerinde çalışır, her tuş vuruşunda disk taranmaz.
- **Gelişmiş arama sözdizimi** — uzantı, klasör, boyut, tarih, sürücü ve dosya/klasör filtreleri.
- **Hızlı filtre çipleri** — Tümü, Resimler, Videolar, Müzik, PDF, Belgeler, Programlar, Arşivler, >100 MB, Bugün.
- **Sıralanabilir sütunlar** — Ad, Klasör Yolu, Boyut, Tür, Değiştirilme Tarihi.
- **Dosya işlemleri** — Aç, klasörde göster, yolu kopyala, yeniden adlandır, özellikler, sil (onaylı). Dosyalar başka uygulamalara sürüklenebilir.
- **Klavye odaklı kullanım** — aramaya odaklan, yolu kopyala, yeniden adlandır ve sil.
- **Koyu ve açık tema** — varsayılan koyu tema, uyumlu açık tema ve Windows koyu başlık çubuğu.
- **Üç dil** — Türkçe, English, Deutsch.
- **Gerçek zamanlı indeks** — yeni, taşınan ve silinen dosyalar anında yansır; `F5` ile tam yeniden tarama yapılır.
- **Hızlı ikili önbellek** — indeks `%LOCALAPPDATA%\FindX\index.bin` dosyasına kaydedilir; sonraki açılışlar anında hazırdır.
- **Otomatik testler** — `test-native.cmd` sorgu ayrıştırma, eşleştirme, filtreleme, sıralama, limit, yerelleştirme ve biçimlendirmeyi kapsar.

## Arama sözdizimi

| Sorgu | Anlamı |
|---|---|
| `rapor` | Adında "rapor" geçenler (birden fazla kelime AND ile birleşir) |
| `"my report"` | Tırnak içindeki ifade tek terim olarak aranır |
| `*.pdf`, `*.mp4` | Uzantı joker karakteri |
| `ext:png` veya `ext:jpg,png` | Bir veya daha fazla uzantı |
| `folder:Games`, `path:Desktop` | Üst klasörde metin arama |
| `size:>100MB`, `size:<1KB`, `size:>=500KB` | Boyut karşılaştırması (`B`, `KB`, `MB`, `GB`, `TB`) |
| `modified:today`, `modified:week`, `modified:month`, `modified:year` | Göreli tarih filtreleri |
| `modified:yesterday` | Dün değiştirilen dosyalar |
| `modified:2026-12-24` | Belirli bir günde değiştirilen dosyalar |
| `type:folder`, `type:file` | Sadece klasörler / sadece dosyalar |
| `drive:C` | Yalnızca belirtilen sürücü |

`dm:` kısaltması `modified:` yerine kullanılabilir; `bugün`, `dün`, `hafta`, `ay`, `yıl` gibi Türkçe anahtar kelimeler de desteklenir. `*` ve `?` joker karakterleri normal terimlerde de çalışır (örneğin `rep*.pdf`).

## Klavye kısayolları

| Kısayol | İşlev |
|---|---|
| `Ctrl+F` | Arama kutusuna odaklan |
| `Esc` | Aramayı temizle |
| `Ctrl+Enter` | Seçili dosyanın klasörünü aç |
| `Ctrl+C` | Seçili dosyanın yolunu kopyala |
| `F2` | Seçili öğeyi yeniden adlandır |
| `Delete` | Seçili öğeyi sil (onay ister) |
| `F5` | Sürücüleri baştan tara |
| `↑` / `↓` | Sonuç listesinde seçimi taşı |
| `Enter` | Seçili öğeyi aç |

## Hızlı başlangıç

### İndir

1. Deponun **Releases** sayfasından **`FindX.exe`** dosyasını indir.
2. `FindX.exe` dosyasını çalıştır. İlk açılışta seçili sürücüler paralel taranır; ilerleme üst çubukta görünür.
3. İndeks `%LOCALAPPDATA%\FindX\index.bin` dosyasına önbelleklenir; sonraki açılışlar anında hazırdır ve değişiklikler canlı izlenir.
4. Ayarlar (dil, tema, sürücüler, hariç klasörler, gizli dosya indeksleme, silme onayı) `%LOCALAPPDATA%\FindX\settings.cfg` dosyasında tutulur ve dişli düğmesinden düzenlenir.

Gereksinim: **Windows 10/11** ve .NET Framework 4.8 (Windows ile birlikte gelir). Kurulum veya ek çalışma zamanı gerekmez.

### Kaynaktan derleme

Gereksinim: Windows 10/11 ve .NET Framework 4.8 (Windows'taki yerleşik `csc.exe` derleyicisi kullanılır).

```powershell
# Depo kökünde FindX.exe üret
build-native.cmd

# Native test paketini çalıştır
test-native.cmd

# Eşdeğer PowerShell betikleri
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\build-native.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\run-native-tests.ps1
```

`build-native.ps1` .NET Framework derleyicisini otomatik bulur, `native\*.cs` dosyalarının tamamını derler, `assets\brand\icon.png` ve `assets\brand\logo-mark.png` kaynaklarını gömer, `assets\brand\icon.ico` ikonunu ve Per-Monitor-V2 DPI manifestini uygular. Sürüm workflow'u her `v*` etiketi için testleri çalıştırır, `FindX.exe` dosyasını üretir ve SHA-256 sağlama toplamıyla birlikte yayınlar.

### Marka görsellerini yeniden üretme

Tüm logo, ikon ve README afişi `assets/brand/logo-original.png` dosyasından üretilir:

```powershell
python scripts\generate_brand_assets.py
```

Gereksinimler: Python 3.10+, `Pillow`, `numpy` ve Windows Segoe UI yazı tipleri. Betik yalnızca `assets/brand/*` dosyalarını yeniden yazar.

## Proje yapısı

```text
.
├── FindX.exe                     # derlenmiş native uygulama (çıktı, .gitignore'da)
├── build-native.cmd              # tek komutla native derleme
├── test-native.cmd               # tek komutla native test paketi
├── assets/
│   ├── brand/                    # logo-original, logo-mark, logo-full, icon, banner
│   └── screenshots/              # README ekran görüntüleri
├── native/                       # C# / WPF uygulaması
│   ├── Program.cs                # giriş noktası
│   ├── App.cs                    # ana pencere: yerleşim, başlangıç, indeks durumu
│   ├── Controls.cs               # sıralama başlıkları, filtre çipleri, bağlam menüsü
│   ├── Dialogs.cs                # yeniden adlandırma istemi + ayarlar penceresi
│   ├── ListActions.cs            # aç, kopyala, yeniden adlandır, sil, sürükle, kısayollar
│   ├── ThemeStyling.cs           # tema + kontrol stilleri
│   ├── UiKit.cs                  # yeniden kullanılabilir WPF kontrolleri ve animasyonlar
│   ├── WindowSupport.cs          # koyu başlık çubuğu + gömülü marka görselleri
│   ├── Palette.cs                # koyu ve açık paletler
│   ├── Localization.cs           # Türkçe / English / Deutsch metinleri
│   ├── Indexer.cs                # paralel tarayıcı, ikili önbellek, izleyiciler, ayarlar
│   ├── SearchEngine.cs           # sorgu ayrıştırıcı ve eşleştirici
│   ├── Models.cs                 # dosya modeli, ayarlar, biçimlendiriciler
│   ├── Theme.cs                  # ortak WPF kontrol stilleri
│   └── FindX.manifest            # Per-Monitor-V2 DPI farkındalığı
├── tests/native/
│   └── SearchEngineTests.cs      # bağımlılıksız test çalıştırıcısı + test senaryoları
├── scripts/
│   ├── build-native.ps1          # csc derlemesi (ikon, manifest, kaynaklar)
│   ├── run-native-tests.ps1      # native testleri derler ve çalıştırır
│   └── generate_brand_assets.py  # logo / ikon / afiş üreticisi
├── .github/workflows/            # CI + sürüm workflow'u
├── README.md · README.tr.md · LICENSE
```

## Marka ve palet

| Öğe | Koyu tema | Açık tema |
|---|---|---|
| Ana pencere / dosya listesi / durum çubuğu | `#151A22` | `#F1F5F9` |
| Üst çubuk, arama alanı, paneller, modal | `#222B38` | `#FFFFFF` |
| Yükseltilmiş yüzeyler / tuş kısayolu arka planı | `#2B3544` | `#E8EEF6` |
| Ayırıcı çizgiler / kenarlıklar | `#354151` | `#E2E8F0` |
| Başlıklar / dosya adları | `#F1F5F9` | `#151A22` |
| Normal metin | `#CBD5E1` | `#334155` |
| İkincil metin ve ikonlar | `#94A3B8` | `#64748B` |
| Vurgu, aktif ikonlar, seçili satır | `#3478F6` | `#3478F6` |

Logo mürekkebi: lacivert `#0B1929` ve mavi `#0064FB`.

| Görsel | Yol |
|---|---|
| README afişi | `assets/brand/banner.png` |
| Şeffaf amblem | `assets/brand/logo-mark.png` |
| Şeffaf yazılı logo | `assets/brand/logo-full.png` |
| Uygulama ikonu | `assets/brand/icon.png`, `assets/brand/icon.ico` |
| Orijinal görsel | `assets/brand/logo-original.png` |

## Yol haritası ve fikirler

- [ ] Sürüm ikililerini kod imzalama + otomatik güncelleme (kod imzalama sertifikası gerektirir; SmartScreen uyarılarını azaltır).
- [ ] Sistem tepsisi simgesi, genel arama kısayolu ve "Windows ile başlat" seçeneği.
- [ ] İlk açılışta sürücü seçimi, iptal düğmesi ve gizlilik notu içeren karşılama ekranı.
- [ ] Bulanık (fuzzy) eşleştirme ve isteğe bağlı düzenli ifade (regex) araması.
- [ ] Marka amblemi için temiz vektör (SVG) kaynağı.
- [ ] İndeks/önbellek kalıcılığı testleri (arama motoru, ayrıştırıcı, yerelleştirme ve biçimlendirme zaten kapsanıyor).

Öneri ve pull request'ler memnuniyetle karşılanır; büyük bir değişiklikten önce konuyu bir issue ile açman yeterli.

## Katkı

1. Depoyu forklayıp bir dal oluştur (`feature/fikrim` veya `fix/hatam`).
2. `test-native.cmd` ve `build-native.cmd` komutlarını çalıştır; GitHub Actions workflow'u yeşil kalmalı.
3. Tema renklerini değiştirirken `native/Palette.cs` içindeki koyu ve açık paletleri güncelle ve iki temada kontrastı kontrol et.
4. Yeni metin eklerken `native/Localization.cs` içindeki Türkçe, İngilizce ve Almanca karşılıkları güncelle.
5. Ne değiştirdiğini ve nasıl test ettiğini açıklayan bir pull request gönder.

## Lisans

[MIT Lisansı](LICENSE) ile yayımlanmıştır. FindX bağımsız bir projedir; voidtools veya Everything arama uygulamasıyla ilişkili değildir.
