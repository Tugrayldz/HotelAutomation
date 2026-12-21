\# Yıldız Butik Otel - Otel Rezervasyon Otomasyonu



\## Projenin Amacı



Bu proje, otellerde müşteri, oda ve rezervasyon

işlemlerinin dijital ortamda yönetilmesini sağlamak

amacıyla geliştirilmiştir.



\## Kullanılan Teknolojiler



\- C#

\- Windows Forms

\- .NET Framework 4.8

\- Microsoft SQL Server

\- SQL Server Management Studio (SSMS)

\- ADO.NET

\- Stored Procedures

\- Git ve GitHub



\## Projenin Özellikleri



\- Kullanıcı giriş sistemi

\- Müşteri ekleme, silme, güncelleme ve listeleme

\- Oda ekleme, silme, güncelleme ve listeleme

\- Rezervasyon ekleme, silme, güncelleme ve listeleme

\- Müşteri, oda ve rezervasyon arama

\- Otomatik konaklama ücreti hesaplama

\- Çakışan rezervasyonların kontrolü

\- Tarihe göre müsait oda sorgulama

\- Rezervasyon durumunu değiştirme

\- Türkçe rezervasyon durumları

\- Telefon ve e-posta format kontrolü

\- Oda tipi, kapasite ve fiyat bilgileri

\- Ana menü üzerinden modüller arasında geçiş

\- Hatalı veri girişlerinin kontrolü

\- Otel konseptine uygun kullanıcı arayüzü



\## Veritabanı Yapısı



Projede 5 tablo ve 18 Stored Procedure bulunmaktadır.



| Tablo | Açıklama |

|---|---|

| Table\_Customer | Müşteri bilgileri |

| Table\_RoomType | Oda tipi, kapasite ve fiyat bilgileri |

| Table\_Room | Oda bilgileri |

| Table\_Reservation | Rezervasyon bilgileri |

| Table\_User | Kullanıcı giriş bilgileri |



Tablolar arasında Primary Key ve Foreign Key

ilişkileri bulunmaktadır.



\## Tablo İlişkileri



\- Table\_Customer ile Table\_Reservation arasında

&#x20; bire çok ilişki bulunmaktadır.

\- Table\_Room ile Table\_Reservation arasında

&#x20; bire çok ilişki bulunmaktadır.

\- Table\_RoomType ile Table\_Room arasında

&#x20; bire çok ilişki bulunmaktadır.



İlişkili tablolardaki bilgiler INNER JOIN

kullanılarak birleştirilmektedir.



\## CRUD İşlemleri



Temel veritabanı işlemleri Stored Procedure

kullanılarak gerçekleştirilmektedir.



\- Create: Kayıt ekleme

\- Read: Kayıt listeleme

\- Update: Kayıt güncelleme

\- Delete: Kayıt silme



\## Rezervasyon Yönetimi



Rezervasyon ücreti, konaklama süresi ile odanın

günlük fiyatı çarpılarak hesaplanmaktadır.



Rezervasyonlar üç farklı durumda tutulmaktadır:



\- Aktif

\- İptal Edildi

\- Tamamlandı



Aynı oda için çakışan aktif rezervasyonların

oluşturulması engellenmektedir.



Seçilen giriş ve çıkış tarihlerine göre müsait

odalar sorgulanabilmektedir.



\## Kurulum



1\. GitHub üzerinden proje dosyalarını indirin.

2\. SQL Server Management Studio uygulamasını açın.

3\. Database.sql dosyasını yeni kurulum için çalıştırın.

4\. HotelAutomation.slnx dosyasını Visual Studio ile açın.

5\. App.config içerisindeki bağlantı ayarlarını

&#x20;  kendi SQL Server sunucunuza göre düzenleyin.

6\. Projeyi derleyin ve çalıştırın.



Database.sql dosyası ilk kurulum içindir.

Her program açılışında tekrar çalıştırılması gerekmez.



\## Demo Kullanıcı Bilgileri



\- Kullanıcı adı: admin

\- Şifre: 123456



Bu hesap eğitim ve test amacıyla oluşturulmuştur.



\## Testler



\- Kullanıcı giriş testi

\- Müşteri işlemleri testi

\- Oda işlemleri testi

\- Rezervasyon işlemleri testi

\- Arama işlemleri testi

\- Hatalı veri girişi testi

\- Rezervasyon çakışma testi

\- Ücret hesaplama testi

\- Müsait oda sorgulama testi

\- Rezervasyon durum güncelleme testi

\- Sıfırdan veritabanı kurulum testi



Veritabanı kurulum dosyası SQL Server 2025

üzerinde başarıyla test edilmiştir.



\## Geliştirme Geçmişi



Proje Git ile sürüm kontrolüne alınmıştır.

İlk geliştirme aşamaları sonradan modül bazlı

commitler halinde kaydedilmiş, sonraki geliştirmeler

ayrı commitlerle takip edilmiştir.



\## Mevcut Sınırlamalar



Demo kullanıcı giriş sistemi gerçek ortamda

kullanım için ek güvenlik geliştirmeleri

gerektirmektedir.



\## Proje Hakkında



Bu proje Yönetim Bilişim Sistemleri bölümü

Veritabanı Yönetim Sistemleri dersi kapsamında

eğitim amacıyla geliştirilmiştir.

## Index ve Trigger İşlemleri

Veritabanı sorgularını desteklemek ve veri bütünlüğünü korumak amacıyla index ve trigger yapıları eklenmiştir.

### Indexler

- IX_Customer_Name: Müşteri adı ve soyadı sorguları.
- IX_Room_Number: Oda numarası sorguları.
- IX_Reservation_Room_Date: Rezervasyon tarihi ve oda çakışma sorguları.

### Triggerlar

- trg_Customer_Operations: Müşteri ekleme, güncelleme ve silme işlemlerinde bilgilendirme.
- trg_Room_Operations: Oda ekleme, güncelleme ve silme işlemlerinde bilgilendirme.
- trg_Reservation_Operations: Rezervasyon ekleme, güncelleme ve silme işlemlerinde bilgilendirme.
- trg_Customer_InsteadOfDelete: Rezervasyonu bulunan müşterilerin silinmesini engelleme.

### Yapılan Testler

- [x] Üç indexin oluşturulması.
- [x] Dört triggerın oluşturulması ve etkinlik kontrolü.
- [x] Müşteri ekleme, güncelleme ve silme trigger testleri.
- [x] Oda güncelleme trigger testi.
- [x] Rezervasyon güncelleme trigger testi.
- [x] Rezervasyonu bulunan müşterinin silinmesinin engellenmesi.

### Güncel Veritabanı Yapısı

- 5 tablo
- 18 Stored Procedure
- 3 ek Nonclustered Index
- 3 AFTER Trigger
- 1 INSTEAD OF DELETE Trigger