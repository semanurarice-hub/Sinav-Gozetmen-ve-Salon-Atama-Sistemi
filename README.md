# Sinav-Gozetmen-ve-Salon-Atama-Sistemi
ASP.NET Core MVC ve SQL Server kullanılarak geliştirilen web tabanlı Sınav Gözetmen ve Salon Atama Sistemi.
# Sınav Gözetmen ve Salon Atama Sistemi

## Proje Hakkında

**Sınav Gözetmen ve Salon Atama Sistemi**, üniversitelerde sınav dönemlerinde gerçekleştirilen sınav planlama, salon atama, gözetmen görevlendirme ve görev takibi süreçlerini yönetmek amacıyla geliştirilmiş web tabanlı bir veritabanı yönetim sistemi projesidir.

Bu proje, **Veritabanı Yönetim Sistemleri Dönem Projesi (2026-2027 Güz)** kapsamında geliştirilmiştir.

Sistem sayesinde sınav koordinatörleri sınav süreçlerini merkezi olarak yönetebilir, uygun salon ve gözetmenleri belirleyebilir; gözetmenler ise kendilerine ait görev bilgilerini ve izin durumlarını takip edebilir.

---

#  Projenin Amacı

- Sınav organizasyon süreçlerini dijital ortama taşımak
- Salon ve gözetmen atama işlemlerini kolaylaştırmak
- Veritabanı kuralları ile veri bütünlüğünü sağlamak
- Çakışmaları ve hatalı atamaları engellemek
- Sınav görev dağılımlarını raporlanabilir hale getirmek

---

#  Kullanıcı Rolleri

## Sınav Koordinatörü

Sistemin ana yöneticisidir.

Yetkileri:

- Akademik dönem tanımlama
- Ders yönetimi
- Salon yönetimi
- Gözetmen yönetimi
- Sınav oluşturma
- Salon atama
- Gözetmen atama/değiştirme
- Sınav kesinleştirme ve iptal işlemleri
- Rapor görüntüleme

---

## Gözetmen

Kendi görevlerini takip eden kullanıcıdır.

Yetkileri:

- Kendisine atanmış sınav görevlerini görüntüleme
- Görev detaylarını inceleme
- İzin günlerini ekleme ve silme

---

#  Sistem Modülleri

##  Giriş Sistemi

- Kullanıcı adı ve şifre ile giriş
- Rol bazlı yetkilendirme
- Kullanıcının rolüne uygun ekranlara yönlendirme


## Tanımlar Modülü

Yönetilen bilgiler:

- Akademik dönem
- Ders
- Salon
- Gözetmen


##  Sınav Yönetimi

Özellikler:

- Sınav oluşturma
- Sınav listeleme
- Taslak sınav yönetimi
- Sınav kesinleştirme
- Sınav iptal işlemleri


##  Salon Atama

- Sınava uygun salonların listelenmesi
- Salon kapasitesi kontrolü
- Salon atama ve kaldırma işlemleri


##  Gözetmen Atama

- Uygun gözetmenlerin listelenmesi
- Gözetmen atama
- Görev değiştirme
- Görev kaldırma


## Görevlerim

Gözetmen kullanıcıları:

- Tarih
- Saat
- Ders
- Salon

bilgileriyle kendi görevlerini görüntüleyebilir.


##  Raporlama

Sistem tarafından oluşturulan raporlar:

- Gözetmen görev çizelgesi
- Salon doluluk raporu
- Gözetmen görev sayıları
- Eksik salon/gözetmen bilgileri

---

#  Veritabanı Tasarımı

Projede **Microsoft SQL Server** kullanılmaktadır.

Veritabanında aşağıdaki temel yapılar bulunmaktadır:

- Kullanıcılar
- Roller
- Dersler
- Sınavlar
- Salonlar
- Gözetmenler
- Sınav-Salon Atamaları
- Sınav-Gözetmen Atamaları
- İzin Günleri
- İşlem Logları
- Uyarılar

Veritabanı tasarımı ilişkisel veritabanı prensiplerine uygun olarak hazırlanmış ve ER diyagramı ile modellenmiştir.

---

#  Kullanılan Veritabanı Nesneleri

Projede iş kuralları uygulama katmanında değil, veritabanı seviyesinde gerçekleştirilmektedir.

Kullanılan yapılar:

- Stored Procedure (SP)
- Trigger
- Function
- View
- Constraint

Bu yapılar sayesinde:

- Çakışan sınav atamaları engellenir
- Salon uygunluğu kontrol edilir
- Gözetmen uygunluğu hesaplanır
- Kurallara aykırı işlemler engellenir

---

#  Uygulanan İş Kuralları

Projede öğrenci numarasına göre belirlenen kural kartı kuralları veritabanı seviyesinde uygulanmaktadır.

Örnek kontroller:

- Bir gözetmenin aynı anda iki sınava atanamaması
- Bir salonun aynı zaman aralığında iki sınava atanamaması
- Salon kapasitesinin yeterli olması
- Gözetmen sayısının öğrenci sayısına göre kontrol edilmesi
- İzin günündeki gözetmenin atanamaması
- Görev yoğunluğu kontrolleri

---

#  Kullanılan Teknolojiler

## Backend

- C#
- ASP.NET Core MVC

## Veritabanı

- Microsoft SQL Server 2016+

## Frontend

- HTML
- CSS
- JavaScript
- Bootstrap

## ORM

- Entity Framework Core

---

#  Kurulum

Projeyi çalıştırmak için:

1. SQL Server kurulumu yapılmalıdır.
2. Veritabanı yedeği (.bak) içeri aktarılmalıdır.
3. Connection String bilgileri düzenlenmelidir.
4. Proje Visual Studio üzerinden açılmalıdır.
5. Uygulama çalıştırılmalıdır.

---

#  Proje Yapısı
