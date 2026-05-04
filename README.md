# 🔍 Yapay Zeka Destekli Endüstriyel Cam Kalite Kontrol Sistemi

Bu proje, üretim hattındaki cam ürünlerde meydana gelen kusurları (çizik, kırık, hata) **YOLOv8** yapay zeka modeli kullanarak gerçek zamanlı olarak tespit eden, mikroservis mimarisine dayalı tam kapsamlı bir kalite kontrol sistemidir.

## 🚀 Projenin Amacı ve Özellikleri
* **Yüksek Doğruluk:** YOLOv8m modeli ile milisaniyeler içinde kusur tespiti ve güven skoru hesaplama.
* **Mikroservis Mimarisi:** Python (Yapay Zeka) ve C# (Backend) servislerinin birbirinden bağımsız, asenkron çalışması.
* **Gerçek Zamanlı Uyarı:** Hatalı ürün tespit edildiğinde operatörü anında uyarma (Buzzer Alarm).
* **Kurumsal Raporlama:** Geçmiş analizlerin JSON tabanlı veritabanında tutulması ve istenildiğinde otomatik PDF raporu (jsPDF) üretilmesi.

## 🏗️ Sistem Mimarisi

Sistem; Frontend (Arayüz), AI Services (Yapay Zeka) ve Backend (Veritabanı) olmak üzere 3 ana katmandan oluşmaktadır:

```mermaid
graph TD
    subgraph Frontend ["Kullanıcı Arayüzü (HTML5 / JS)"]
        A["Operatör Görsel Yükler"] --> B("Resim Base64'e Çevrilir")
        G["Yapay Zeka Sonucu Gelir"] --> H["Canvas Üzerine Kutular Çizilir"]
        G --> I{"Kusur Var mı?"}
        I -- "Evet" --> J["Buzzer Alarmı Çalınır"]
        I -- "Hayır" --> K["Sistem Hazır Bekler"]
        
        B -- "Sonuçları C# Backend'e İlet" --> L("Kayıt ve Tablo Güncelleme")
    end

    subgraph AIService ["Yapay Zeka Mikroservisi (Python - Port: 8000)"]
        B -- "HTTP POST İstegi" --> C{"FastAPI Sunucusu"}
        C -- "Görüntü İşleme" --> D["YOLOv8m CNN Modeli"]
        D -- "Koordinat & Sınıf Tespiti" --> C
        C -- "JSON Analiz Yanıtı" --> G
    end

    subgraph BackendService ["Sunucu ve Veritabanı (C# .NET 8 - Port: 5149)"]
        L -- "HTTP POST Asenkron" --> M{"ASP.NET Core API"}
        M -- "JSON Serileştirme" --> N[("camkontrol_veritabani.json")]
        N -- "Tüm Geçmişi Çek" --> M
        M -- "HTTP GET" --> O["Ekrandaki Tablo/PDF Güncellenir"]
    end

    style Frontend fill:#f9f9f9,stroke:#333,stroke-width:2px
    style AIService fill:#e1f5fe,stroke:#0288d1,stroke-width:2px
    style BackendService fill:#e8f5e9,stroke:#388e3c,stroke-width:2px
```

## 🛠️ Kullanılan Teknolojiler
* **Yapay Zeka:** Python, FastAPI, Ultralytics YOLOv8m
* **Backend:** C#, ASP.NET Core 8.0 Web API
* **Frontend:** HTML5, Vanilla JavaScript, Canvas API, jsPDF

## ⚙️ Kurulum ve Çalıştırma

> ⚠️ **ÖNEMLİ NOT:** GitHub dosya boyutu sınırları nedeniyle YOLOv8 modelinin ağırlık dosyası (`best.pt`) bu depoya dahil edilmemiştir. Sistemi çalıştırmak için modeli [BURAYA TIKLAYARAK](https://drive.google.com/file/d/1QQlWWbMQUTDJngWo6iz8meQQ_pvT59VG/view?usp=sharing) indirin ve `AI_Services` klasörünün içine yerleştirin.

### 1. Yapay Zeka Servisini Başlatma
```bash
cd AI_Services
pip install -r requirements.txt
uvicorn api:app --reload --port 8000
```

### 2. C# Backend Servisini Başlatma
```bash
cd Backend
dotnet run
```

### 3. Arayüzü Açma
`Frontend` klasöründeki `index.html` dosyasını tarayıcınızda açarak sistemi kullanmaya başlayabilirsiniz.