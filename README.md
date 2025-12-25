# LLM ChatBot - Masaüstü Uygulaması

Modern ve kullanıcı dostu bir grafik arayüze sahip, OpenAI API entegreli C# WPF masaüstü chatbot uygulaması.

## Özellikler

- ✨ Modern ve kullanıcı dostu arayüz
- 💬 Gerçek zamanlı sohbet deneyimi
- 🤖 OpenAI GPT-3.5-turbo entegrasyonu
- 🎨 Özelleştirilebilir renk şeması
- 📱 Responsive tasarım
- ⚡ Hızlı ve akıcı kullanıcı deneyimi

## Gereksinimler

- .NET 8.0 SDK veya üzeri
- Windows işletim sistemi
- OpenAI API anahtarı

## Kurulum

1. Projeyi klonlayın veya indirin
2. `appsettings.json` dosyasını açın ve `YOUR_API_KEY_HERE` kısmını kendi OpenAI API anahtarınızla değiştirin:

```json
{
  "OpenAI": {
    "ApiKey": "sk-your-actual-api-key-here"
  }
}
```

Alternatif olarak, `OPENAI_API_KEY` environment variable'ını da kullanabilirsiniz.

3. Projeyi derleyin ve çalıştırın:

```bash
dotnet restore
dotnet build
dotnet run
```

## Kullanım

1. Uygulamayı başlatın
2. Alt kısımdaki metin kutusuna mesajınızı yazın
3. "Gönder" butonuna tıklayın veya Enter tuşuna basın
4. Bot yanıtını bekleyin
5. Sohbeti temizlemek için üst kısımdaki "Temizle" butonunu kullanın

## Proje Yapısı

```
ChatBotLLM/
├── MainWindow.xaml          # Ana pencere UI
├── MainWindow.xaml.cs       # Ana pencere kod mantığı
├── App.xaml                 # Uygulama kaynakları
├── App.xaml.cs              # Uygulama başlangıç kodu
├── Models/
│   └── ChatMessage.cs      # Mesaj modeli
├── Services/
│   └── OpenAIService.cs    # OpenAI API servisi
├── appsettings.json        # Yapılandırma dosyası
└── ChatBotLLM.csproj       # Proje dosyası
```

## Özelleştirme

### Model Değiştirme

`Services/OpenAIService.cs` dosyasında `model` parametresini değiştirerek farklı bir OpenAI modeli kullanabilirsiniz:

```csharp
model = "gpt-4"  // veya "gpt-3.5-turbo", "gpt-4-turbo" vb.
```

### Renk Şeması

`App.xaml` dosyasındaki `Application.Resources` bölümünden renkleri özelleştirebilirsiniz.

## Lisans

Bu proje eğitim amaçlıdır.

## Notlar

- API anahtarınızı asla public repository'lere yüklemeyin
- OpenAI API kullanımı ücretlidir, kullanım limitlerinizi kontrol edin
- İnternet bağlantısı gereklidir


