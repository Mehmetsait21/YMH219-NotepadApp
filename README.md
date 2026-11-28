# Not Defteri Uygulaması (YMH219-NotepadApp)

Notları bilgisayarda kalıcı olarak saklayan bir Windows Forms uygulaması.
Notlar JSON biçiminde serileştirilerek dosyaya kaydedilir ve uygulama
açıldığında otomatik olarak geri yüklenir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak geliştirilmiştir.

## Kullanılan Teknolojiler
- C# / .NET 9
- Windows Forms
- System.IO (File, StreamWriter) — dosya işlemleri
- System.Text.Json — serileştirme (.NET içinde gelir, ek NuGet paketi gerekmez)

## Kurulum ve Çalıştırma
1. Visual Studio 2022 veya üzerini ".NET masaüstü geliştirme" iş yüküyle kurun.
2. Depoyu klonlayın:
   `git clone https://github.com/Mehmetsait21/YMH219-NotepadApp.git`
3. `NotepadApp/NotepadApp.sln` dosyasını Visual Studio ile açın.
4. F5 ile çalıştırın.

Notlar şu dosyada saklanır:
`%AppData%\NotepadApp\notlar.json`

## Özellikler
- Başlık ve içerikten oluşan not ekleme, listeleme, düzenleme ve silme
- Her not için oluşturma ve son düzenleme tarihi
- Notların JSON dosyasına kaydedilmesi ve açılışta otomatik yüklenmesi
- Her işlemden sonra ve uygulama kapanırken otomatik kaydetme
- Seçili notu düz metin (.txt) olarak dışa aktarma
- Başlığa veya içeriğe göre arama/filtreleme
- Menü ve klavye kısayolları (Ctrl+N, Ctrl+S, Ctrl+E)
- Hata yönetimi: dosya yoksa boş listeyle başlama, bozuk JSON dosyasında
  yedek alıp kullanıcıyı uyarma, yazma hatalarında mesaj gösterme

## Ekran Görüntüleri
![Ana ekran](screenshots/1.png)
![Ekran görüntüsü 2](screenshots/2.png)

## Proje Yapısı
- `Not.cs` — Tek bir notu temsil eden sınıf
- `NotDeposu.cs` — `List<Not>` koleksiyonu, JSON kaydet/yükle ve TXT dışa aktarma
- `Form1.cs` — Arayüz olayları ve kullanıcı etkileşimi

## Bilinen Sınırlamalar / Geliştirme Notları
- Bir notta yapılan değişiklik, Kaydet'e basılmadan başka nota geçilirse kaybolur.
- İçerik düz metin olarak saklanır; yazı tipi gibi biçimlendirmeler kaydedilmez.
- Kategori/etiket desteği yoktur.
- Uygulama yalnızca Windows'ta çalışır (Windows Forms).

## Geliştiren
- Ad Soyad: Mehmet Sait TAYŞİ
- Öğrenci No: 250541074 
