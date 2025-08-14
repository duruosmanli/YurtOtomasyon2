## &#x20;YurtOtomasyon2

Kapsamlı bir yurt yönetim sistemi projesi. Öğrenci kayıt, ödeme takibi, personel yönetimi, gelir-gider analizi ve RFID tabanlı giriş-çıkış kontrolü gibi pek çok işlevi barındırır.

---

### &#x20;İçindekiler

* [📌 Özellikler](#özellikler)
* [💻 Teknolojiler](#teknolojiler)
* [⚙️ Kurulum](#kurulum)
* [🚀 Kullanım](#kullanım)
* [🧪 Test](#test)
* [📦 Dağıtım](#dağıtım)
* [🛠 Katkı](#katkı)
* [📝 Lisans](#lisans)

---

### &#x20;Özellikler

* **Öğrenci Yönetimi:** Kayıt, güncelleme, silme, listeleme
* **Bölümler Modülü:** Bölüm ekleme, düzenleme, silme
* **Ödeme Takibi:** Öğrenci gelirlerini takip etme
* **Gider Yönetimi:** Gider tanımlama ve listeleme
* **İstatistikler:** Öğrenci başına gelir-gider grafikleri
* **Personel Yönetimi:** Personel bilgileri ve görev yetkileri
* **RFID Giriş-Çıkış:** Arduino + RC522 ile kart tanıma
* **Kolay ER Diyagramı ve Veri Modeli**

---

### &#x20;Teknolojiler

| Katman       | Teknoloji       |
| ------------ | --------------- |
| Backend UI   | C# (.NET)       |
| Veritabanı   | SQL Server      |
| Arduino/RFID | Arduino + RC522 |

* Windows Forms veya WPF ile masaüstü arayüz
* SQL Server üzerinde ilişkisel veritabanı
* Ek `additional/VTYS` klasöründe Arduino kodları

---

### &#x20;Kurulum

1. Repoyu klonlayın

   ```
   git clone https://github.com/duruosmanli/YurtOtomasyon2.git
   ```
2. SQL Server’da `data.sql` veya `yedek.bak` dosyası ile veritabanını oluşturun.
3. Çözüm dosyasını Visual Studio’da açın.
4. `App.config` içindeki bağlantı dizesini yerel veritabanınıza göre ayarlayın.
5. Arduino için `additional/VTYS` klasöründeki `.ino` dosyalarını yükleyin (RC522 kütüphanelerini unutmayın).

---

### &#x20;Kullanım

* Uygulamayı çalıştırın (Debug/Release).
* Giriş ekranından yönetici bilgileriyle (varsa) oturum açın.
* Öğrenci, bölüm, personel gibi temel verileri girin.
* “Ödeme Al” modülüyle öğrenci ödemelerini yapın.
* “Giderler” kısmında harcamaları kaydedin.
* “İstatistikler”ten gelir–gider grafiklerinizi görüntüleyin.
* Kartlı giriş-çıkış için Arduino sistemi etkinleştirerek öğrenci girişlerini takip edin.

---

### &#x20;Test

* **Birincil testler:** Öğrenci kaydı/güncelleme/silme testleri.
* **Ödeme & Gider:** Raporların doğru hesaplandığını doğrulayın.
* **RFID Paneli:** Kart okutulduğunda doğru loglama yapıldığını kontrol edin.
* **Hata senaryoları:** Zaten mevcut öğrenciyle çakışma, eksik alan, veritabanı hataları gibi durumları test edin.

---

### &#x20;Dağıtım

1. Visual Studio’dan `Release` modda derleyin.
2. Çıkan `exe`, `dll` ve `App.config` dosyalarını aynı klasöre taşıyın.
3. SQL Server veritabanını `.bak` veya `.mdf` ile beraber deploy edin.
4. Arduino sistemini ayrı bir USB bağlantı ile çalıştırın.

---

### &#x20;Katkı

Proje açık kaynaklıdır. Dilerseniz katkıda bulunabilirsiniz:

1. Repoyu fork’layın
2. Kendi branch’inizi oluşturun (`feature/ozellik-adi`)
3. Değişiklik yapın ve commit’leyin
4. Pull request açarak katkınızı gönderin

Tüm istekler dikkatle incelenir ve geri dönüş sağlanır.

---

### &#x20;Lisans

Bu proje MIT lisansı ile lisanslanmıştır. Ayrıntılar için `LICENSE` dosyasını inceleyebilirsiniz.

---

## English Version

### &#x20;YurtOtomasyon2

A dormitory management system: student registration, fee tracking, personnel management, financial overview, and RFID-based entry control.

---

### &#x20;Features

* **Student Management:** CRUD operations
* **Departments:** Manage dormitory sections
* **Payments:** Track fees
* **Expenses:** Record and list outflows
* **Analytics:** Income vs. expense statistics
* **Staff Management:** Admin & personnel records
* **RFID Check-in/out:** Arduino + RC522 integration
* **Database Model:** ER diagrams included

---

### &#x20;Tech Stack

* **Desktop:** C# (.NET)
* **Database:** SQL Server
* **Hardware:** Arduino Uno + RC522 module

---

### &#x20;Setup Instructions

1. Clone the repo: `git clone https://github.com/duruosmanli/YurtOtomasyon2.git`
2. Restore DB using `data.sql` or `yedek.bak`
3. Open the solution in Visual Studio
4. Update connection string in `App.config`
5. Upload Arduino `.ino` from `additional/VTYS` folder

---

### &#x20;Usage

* Run the app in Debug/Release
* Log in with admin credentials
* Add/Edit/Delete students, departments, staff
* Process payments under “Ödeme Al”
* Log expenses in “Giderler”
* Visualize data in “İstatistikler”
* Use RFID door panel to track student entries

---

### &#x20;Testing

* CRUD functionality
* Payment and expense accuracy
* RFID entry logging
* Edge cases: duplicate data, missing fields, DB errors

---

### &#x20;Deployment

* Build in Release mode
* Package exe, dll, config
* Deploy SQL Server DB
* Connect Arduino to production environment

---

### &#x20;Contributing

* Fork → feature branch → commit → open PR
* Feedback and suggestions welcome

---

### &#x20;License

Distributed under the MIT License. See `LICENSE` for more details.

---

🧠 **Notlar & İpuçları:**

* `additional/VTYS` klasörü altında Arduino kodlarını ve rehberleri paylaşmayı unutmayın.
* Daha iyi rehberlik için ekran görüntüleri veya GIF’ler ekleyebilirsiniz.
* Veritabanına yeni tablolar eklenirse ER diyagramlarını güncelleyin.

README taslağını daha da özelleştirmemi isterseniz, istediğiniz detayları söylerseniz hemen ekleyebilirim. 😊
