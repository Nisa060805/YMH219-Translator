# Çok Dilli Sözlük ve Çeviri Uygulaması (YMH219-Translator)

## Proje Adı ve Kısa Açıklama
**YMH219-Translator**, Fırat Üniversitesi Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilmiş C# Windows Forms tabanlı masaüstü çeviri uygulamasıdır.

## Kullanılan Teknoloji / NuGet Paketleri
* **Programlama Dili:** C# (.NET Windows Forms)
* **HTTP İletişimi:** `System.Net.Http.HttpClient`
* **JSON Çözümleme:** `System.Text.Json`
* **Kullanılan Çeviri API:** MyMemory Translation API

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın.
2. `YMH219-Translator.sln` çözüm dosyasını Visual Studio ile açıp `F5` ile çalıştırın.

## Uygulamanın Temel Özellikleri
* Çoklu dil desteği (Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça, Japonca).
* `async/await` mimarisi ile donmayan arayüz.
* `CeviriServisi` sınıfı ile izole edilmiş API iletişimi ve çevrimdışı hata yönetimi.
* Dil yer değiştirme (`⇄`) ve çeviri geçmişi listeleme.

## Ekran Görüntüleri
### 1. Başarılı Çeviri İşlemi
![Başarılı Çeviri](screenshots/ekran1.png)

### 2. Çevrimdışı Durum ve Hata Yönetimi
![Hata Yönetimi](screenshots/ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
* Ücretsiz MyMemory API günlük karakter limitine tabidir.
* Çevrimdışı durumda kullanıcıya uyarı mesajı gösterilir.

## Öğrenci Bilgileri
* **Adı Soyadı:** Nisanur Kırtepe
* **Öğrenci Numarası:** 250541079
