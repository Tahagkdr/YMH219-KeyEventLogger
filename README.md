# YMH219-KeyEventLogger

Klavye olaylarının nasıl yakalandığını gösteren eğitsel bir Windows Forms uygulamasıdır. Yalnızca kendi penceresi aktifken basılan tuşları gösterir.

## Kullanılan Teknolojiler

- C# / .NET (Windows Forms)
- System.IO (dosya işlemleri)
- Ek NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. `git clone https://github.com/Tahagkdr/YMH219-KeyEventLogger.git`
2. `KeyEventLogger` klasöründeki çözüm dosyasını Visual Studio ile açın.
3. `F5` tuşuna basın.

## Temel Özellikler

- Basılan tuşun adını ve zamanını listeleme
- Başlat / Durdur ile kayıt kontrolü
- Kayıt durumunu gösteren renkli gösterge
- Kayıtları temizleme
- Kayıtları `.txt` dosyasına kaydetme

## Ekran Görüntüleri

![Kayıt açık](ekran1.png)

![Kayıt kapalı](ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Yalnızca uygulama penceresi odaktayken çalışır (bilinçli bir güvenlik sınırı).
- Kayıtlar kullanıcı kaydetmezse uygulama kapanınca silinir.
- Tuş istatistiği ve tarih filtresi yoktur.

## Öğrenci

- **Ad Soyad:** Muhammed Taha Gökdere
- **Öğrenci Numarası:** 250541092