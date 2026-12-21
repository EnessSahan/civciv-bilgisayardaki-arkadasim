<p align="center">
  <img src="assets/civciv-logo.png" width="132" alt="Civciv — Bilgisayardaki Arkadaşım Logo" />
</p>

<h1 align="center">🐥 Civciv — Bilgisayardaki Arkadaşım</h1>

<p align="center">
  <strong>Sadece 30 KB tek dosya ve ~24 MB RAM!</strong><br/>
  Ekranda ne yaptığınızı sessizce takip eden, tıkladığınızda o an çalan şarkıya veya çalıştığınız uygulamaya göre esprili Türkçe yorumlar yapan ultra hafif piksel-art Minecraft civcivi masaüstü dostu.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Platform-Windows_10%2F11-0078D6?style=for-the-badge&logo=windows" />
  <img src="https://img.shields.io/badge/C%23-.NET_WinForms-68217A?style=for-the-badge" />
  <img src="https://img.shields.io/badge/Boyut-30_KB-22c55e?style=for-the-badge" />
  <img src="https://img.shields.io/badge/RAM-~24_MB-38bdf8?style=for-the-badge" />
  <img src="https://img.shields.io/badge/Lisans-MIT-facc15?style=for-the-badge" />
</p>

---

## 🖼️ Örnek Ekran Görüntüleri

<table>
  <tr>
    <td align="center">
      <img src="assets/preview-music.png" alt="Müzik Tepkisi" /><br/>
      <sub><b>🎵 YouTube / Spotify Şarkı Tepkisi</b></sub>
    </td>
    <td align="center">
      <img src="assets/preview-coding.png" alt="Kodlama Tepkisi" /><br/>
      <sub><b>💻 Kod Yazarken Anlık Yorumlar</b></sub>
    </td>
  </tr>
  <tr>
    <td colspan="2" align="center">
      <img src="assets/preview-sahan.png" width="75%" alt="Ultra Hafif C# Performansı" /><br/>
      <sub><b>⚡ Ultra Hafif Yerel C# Performansı & Uygulama Takibi</b></sub>
    </td>
  </tr>
</table>

---

## ✨ Neden Civciv?

| Özellik | Electron / Web Tabanlı Pet'ler | 🐥 Civciv (Yerel C#) |
| :--- | :---: | :---: |
| **Dosya Boyutu** | ~150–400 MB | **30.5 KB** (tek `.exe`) |
| **RAM Tüketimi** | ~200+ MB (4–5 süreç) | **~24 MB** (tek süreç) |
| **Kurulum** | Node.js / Runtime gerekir | **Sıfır kurulum — çift tıkla aç!** |
| **CPU Kullanımı** | Sürekli Chromium yükü | **~%0.0 – %0.1** |
| **Gizlilik** | Çoğu buluta bağlanır | **%100 Çevrimdışı & Yerel** |

---

## 🎯 Özellikler

- **Pixel-Art Minecraft Civcivi:** 16×16 keskin piksel grafikli, göz kırpan, kanat çırpan ve tıklayınca zıplayan minik masaüstü arkadaşı.
- **Sıfır Kalabalık, Tam Şeffaf Pencere:** Başlık çubuğu yok, gereksiz menü barı yok — sadece köşede sizi izleyen minik civciv *(kapatmak için fareyi üstüne getirince sağ üstte minik `×` çıkar)*.
- **Akıllı Şarkı & Uygulama Takibi:** Windows Win32 API ile aktif pencere başlığını yerel olarak okur:
  - YouTube / Spotify'da dinlediğiniz şarkıya özel tepki verir *(örn. "Ateşten Gömlek" → "Oooo Ateşten Gömlek! Topraktan çömlekler, efsane parça!")*,
  - Visual Studio / VS Code, oyunlar (Minecraft, Forza, Valorant vb.), Discord, SolidWorks ve tarayıcı sekmelerinize göre esprili Türkçe yorumlar yapar.
- **Rahatsız Etmeyen Tempo:** Kendiliğinden sadece 4–6 dakikada bir veya farklı bir uygulamaya geçtiğinizde konuşur; istediğiniz zaman **üstüne tıklayarak** anında yorum alabilirsiniz.
- **Sürükle & Bırak:** Fareyle tutup istediğiniz monitörde dilediğiniz köşeye bırakabilirsiniz.

---

## 🚀 İndirme ve Kullanım

### Seçenek 1: Hemen Çalıştır (Kurulumsuz)
1. Bu depodaki **`Civciv.exe`** dosyasını indirin (veya Releases bölümünden alın).
2. Çift tıklayın — hiçbir ek kurulum gerekmeden sağ alt köşede açılır!

### Seçenek 2: Kaynak Koddan 1 Saniyede Derle
Windows 10/11 ile birlikte gelen `.NET Framework` derleyicisi yeterlidir (Visual Studio bile gerekmez):
```bash
git clone https://github.com/KULLANICI_ADIN/civciv-bilgisayardaki-arkadasim.git
cd civciv-bilgisayardaki-arkadasim
DERLE.bat
```

---

## 🛠️ Kendi Sözlerinizi & Şarkı Tepkilerinizi Ekleyin

`CivcivApp.cs` dosyasını açıp `SpecialReactions` veya `CategoryComments` dizilerine kendi esprilerinizi ekleyin, ardından `DERLE.bat` dosyasını çalıştırın — yeni `Civciv.exe` 1 saniyede hazır!

---

## 🔒 Gizlilik

Uygulama **hiçbir ağ bağlantısı açmaz**, ekran görüntüsü almaz ve hiçbir veriyi dışarı göndermez. Yalnızca o anki pencere başlığını bellekte anlık olarak okuyup yerel yorum üretir.

---

## 📄 Lisans

Bu proje **MIT Lisansı** ile açık kaynak olarak paylaşılmıştır. Dilediğiniz gibi kullanabilir, geliştirebilir ve paylaşabilirsiniz! Detaylar için [LICENSE](LICENSE) dosyasına bakın.
