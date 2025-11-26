📦 MiniERP - Stok ve Sipariş Yönetim Sistemi
C# Windows Forms ve SQL Server kullanılarak geliştirilmiş, ürünleri, kategorileri ve stok takibini yönetmek için tasarlanmış sağlam bir Masaüstü ERP uygulaması. Bu proje, N-Katmanlı Mimari, İleri Seviye OOP Prensipleri ve Veritabanı Optimizasyon tekniklerinin uygulanmasını göstermektedir.

🚀 Temel Özellikler
Ürün Yönetimi: Ürünler için tam CRUD operasyonları (Oluştur, Oku, Güncelle, Sil).

Kategori Yönetimi: İlişkisel veritabanı mantığı kullanılarak dinamik kategori ataması.

Gelişmiş Raporlama:

Kritik Stok Uyarıları (20'den az ürün).

Fiyat Sıralaması (Yüksekten Düşüğe).

Gerçek Zamanlı Arama (Yazarken anında filtreleme).

Excel Entegrasyonu: Harici raporlama için tek tıkla Excel'e veri aktarımı.

Güvenlik & Doğrulama:

Girdi doğrulama (Boş veya geçersiz verilerin önlenmesi).

Silme onayı iletişim kutuları.

Enum'larla tip güvenliği sağlanmış kodlama.

🛠 Teknolojiler & Mimari
Bu proje, kodun bakımını ve sorumlulukların ayrımını sağlamak için Katmanlı Mimari (N-Tier) yaklaşımı kullanılarak inşa edilmiştir.

Dil: C# (.NET Framework)

Kullanıcı Arayüzü: Windows Forms (WinForms)

Veritabanı: Microsoft SQL Server (MSSQL)

Veri Erişimi: ADO.NET

Sorgulama: LINQ (Language Integrated Query)

🏗 Teknik Vurgular
Nesne Yönelimli Programlama (OOP) Prensipleri:

Soyut Sınıflar & Kalıtım: Türetilmiş Elektronik ve Giyim sınıflarına sahip temel Urun sınıfı.

Çok Biçimlilik (Polymorphism): Farklı ürün tiplerini dinamik olarak yönetme.

Veritabanı Optimizasyonu:

Stored Procedures (Saklı Yordamlar): Güvenliği ve performansı artırmak için Ekleme, Güncelleme ve Silme işlemlerinde kullanıldı.

DTO (Data Transfer Objects - Veri Transfer Nesneleri): Tabloları birleştirmek ve kullanıcı dostu veriler göstermek için kullanıldı (örneğin, ID yerine "Kategori Adı" göstermek).

Tasarım Desenleri:

Repository Pattern (Dal Uygulaması): Veri erişim mantığı DataAccess katmanında izole edildi.

📸 Ekran Görüntüleri
(Ana Form, Ürün Ekleme ekranı ve Excel Dışa Aktarma işlemine ait ekran görüntülerinizi buraya yükleyebilirsiniz)

⚙️ Kurulum & Ayarlar
Depoyu klonlayın:

bash
git clone https://github.com/kullaniciadiniz/MiniERP.git
Veritabanı Kurulumu:

SQL Server Management Studio'yu (SSMS) açın.

Veritabanını, tabloları ve saklı yordamları oluşturmak için repo içindeki database_script.sql dosyasını çalıştırın.

Not: Veritabanı adının MiniERP_Db olduğundan emin olun.

Bağlantıyı Yapılandırın:

DataAccess/UrunDal.cs dosyasını açın.

ConnectionString değişkenini, kendi yerel SQL Server örneğinizle eşleşecek şekilde güncelleyin.

Çalıştırın:

Çözümü Visual Studio'da açın.

Başlat'a tıklayın.

👨‍💻 Yazar
[Adınız Soyadınız] - Yazılım Geliştirici

Bu proje, C#, SQL ve Yazılım Mimarisi prensiplerinde uzmanlaşmak amacıyla eğitim amaçlı geliştirilmiştir.