# 📚 BookStore Management System (Kitab Satış Sistemi)

**Entity Framework Core (EF Core)** və **.NET 10 Console Application** əsasında qurulmuş Kitab Satış və İdarəetmə Sistemi.

## 🎯 Funksional İmkanlar

### 1. Kitablar (Books)
- **1.1** Yeni kitab əlavə et (ad, qiymət, stok, nəşr ili, müəllif, janr)
- **1.2** Bütün kitabları göstər
- **1.3** Ad, müəllif və ya janra görə axtar
- **1.4** Kitab redaktə et (ad, qiymət, stok)
- **1.5** Kitabı sil (sifarişdə istifadə olunubsa təhlükəsiz qoruma ilə)

### 2. Müəlliflər (Authors)
- **2.1** Yeni müəllif əlavə et
- **2.2** Bütün müəllifləri göstər
- **2.3** Müəllifin kitablarını göstər

### 3. Janrlar (Genres)
- **3.1** Yeni janr əlavə et
- **3.2** Bütün janrları göstər
- **3.3** Janra görə kitabları göstər

### 4. Müştərilər və Sifarişlər (Customers & Orders)
- **4.1** Yeni müştəri qeydiyyatı
- **4.2** Yeni sifariş yarat (müştəri seç, kitab seç, say seç; stok yoxlanışı və avtomatik stok azaldılması)
- **4.3** Müştərinin və ya bütün sifarişlərin detallarına baxış (tarix, cəmi məbləğ, kitablar)

## 🛠 Texnologiyalar
- **.NET 10** (Console Application)
- **Entity Framework Core 10.0** (`Microsoft.EntityFrameworkCore.Sqlite`)
- **SQLite** (əlavə server quraşdırılması tələb etmir; ilk işə salındıqda `bookstore.db` avtomatik yaradılır və ilkin nümunə məlumatlarla doldurulur)

## 🚀 İşə Salmaq Üçün
```bash
git clone https://github.com/shahinjk-cpu/BookStoreSystem.git
cd BookStoreSystem
dotnet run
```
