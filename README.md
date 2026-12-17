\# Otel Rezervasyon Otomasyonu



\## Projenin Amacı



Bu proje, otellerde müşteri, oda ve rezervasyon işlemlerinin dijital ortamda yönetilmesini sağlamak amacıyla geliştirilmiştir.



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

\- Rezervasyon oluşturma, silme, güncelleme ve listeleme

\- Otomatik konaklama ücreti hesaplama

\- Çakışan aktif rezervasyonların kontrolü

\- Oda tipi ve kapasite yönetimi

\- Ana menü üzerinden modüller arasında geçiş

\- Veritabanı hata kontrolleri



\## Veritabanı Yapısı



| Tablo | Açıklama |

|---|---|

| Table\_Customer | Müşteri bilgileri |

| Table\_RoomType | Oda tipleri, kapasiteleri ve fiyatları |

| Table\_Room | Oda bilgileri |

| Table\_Reservation | Rezervasyon bilgileri |

| Table\_User | Kullanıcı giriş bilgileri |



Tablolar arasında Primary Key ve Foreign Key ilişkileri bulunmaktadır.



\## CRUD İşlemleri



Projede dört temel veritabanı işlemi Stored Procedure kullanılarak gerçekleştirilmektedir.



\- Create: Kayıt ekleme

\- Read: Kayıt listeleme

\- Update: Kayıt güncelleme

\- Delete: Kayıt silme



\## Kurulum



1\. GitHub üzerinden proje dosyalarını indirin.

2\. SQL Server Management Studio uygulamasını açın.

3\. Database.sql dosyasını açarak yeni bir kurulum için çalıştırın.

4\. HotelAutomation.slnx dosyasını Visual Studio ile açın.

5\. App.config içerisindeki bağlantı ayarlarını kendi SQL Server sunucunuza göre düzenleyin.

6\. Projeyi derleyin ve çalıştırın.



\## Demo Kullanıcı Bilgileri



\- Kullanıcı adı: admin

\- Şifre: 123456



Bu hesap yalnızca eğitim ve test amacıyla oluşturulmuştur.



\## Geliştirme Geçmişi



Proje Git ile sürüm kontrolüne alınmıştır. İlk geliştirme aşamaları sonradan modül bazlı commitler halinde kaydedilmiş, sonraki düzenlemeler ayrı commitlerle takip edilmiştir.



\## Mevcut Sınırlamalar



\- Rezervasyon durumunu değiştirme özelliği henüz eklenmemiştir.

\- Demo giriş sistemi gerçek ortamda kullanım için ek güvenlik geliştirmeleri gerektirmektedir.

\- Veritabanı kurulum dosyası SQL Server 2025 üzerinde test edilmiştir.



\## Proje Hakkında



Bu proje Yönetim Bilişim Sistemleri bölümü Veritabanı Yönetim Sistemleri dersi kapsamında eğitim amacıyla geliştirilmiştir.

