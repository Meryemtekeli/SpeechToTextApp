<div align="center">

# 🎙️ SpeechToTextApp

**Mikrofondan alınan konuşmayı gerçek zamanlı olarak metne dönüştüren masaüstü uygulaması**

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/WinForms-0078D4?style=for-the-badge&logo=windows&logoColor=white)

</div>

---

## 📌 Genel Bakış

SpeechToTextApp, Windows'un yerleşik konuşma tanıma motorunu kullanarak mikrofondan gelen sesi anlık olarak metne çevirir. Uygulama, sistemde yüklü tanıyıcıları algılar ve en uygun dili otomatik olarak seçer.

## ✨ Özellikler

- 🗣️ **Gerçek zamanlı dikte:** konuşma anında metne dönüştürülür
- 🌐 **Otomatik dil seçimi:** önce Türkçe (`tr-TR`), yoksa İngilizce (`en-US`) tanıyıcı kullanılır
- 🔁 **Yedek dilbilgisi:** dikte modu yüklenemezse alternatif gramere geçilir
- ▶️ **Başlat / Durdur** kontrolü ve renkli durum göstergesi
- 🩺 **Tanılama:** sistemde tanıyıcı yoksa kullanıcı açıkça bilgilendirilir

## 🚀 Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/Meryemtekeli/SpeechToTextApp.git
   ```
2. `SpeechToTextApp.sln` dosyasını Visual Studio ile açıp çalıştırın.

> **Gereksinim:** Windows'ta en az bir konuşma tanıma dil paketi yüklü olmalıdır.
> *Ayarlar → Zaman ve Dil → Konuşma* bölümünden ekleyebilirsiniz.

## 🛠️ Kullanılan Teknolojiler

- **Konuşma tanıma:** `System.Speech.Recognition` (SpeechRecognitionEngine, DictationGrammar)
- **Arayüz:** Windows Forms
