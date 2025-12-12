# 💰 WebChangeNotifier

Mynet Finans'tan USD/TRY kurunu izleyen ve değişiklik olduğunda Telegram üzerinden bildirim gönderen bir .NET uygulaması.

## 📋 Özellikler

- ✅ Gerçek zamanlı USD kuru takibi
- ✅ Telegram anlık bildirimleri
- ✅ Headless Chrome ile arka planda çalışma
- ✅ Yapılandırılabilir kontrol aralığı

## 📱 Ekran Görüntüsü

![Telegram Bildirimleri](screenshot.png)

## 🚀 Kurulum

### Gereksinimler

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Google Chrome](https://www.google.com/chrome/) yüklü olmalı
- Telegram Bot Token ([BotFather](https://t.me/botfather) üzerinden alınır)

### Adımlar

1. **Repo'yu klonlayın:**
   ```bash
   git clone https://github.com/YOUR_USERNAME/WebChangeNotifier.git
   cd WebChangeNotifier
   ```

2. **Ayar dosyasını oluşturun:**
   ```bash
   cp appsettings.example.json appsettings.json
   ```

3. **`appsettings.json` dosyasını düzenleyin:**
   ```json
   {
     "Telegram": {
       "BotToken": "YOUR_BOT_TOKEN_HERE",
       "ChatId": YOUR_CHAT_ID
     },
     "Settings": {
       "Url": "https://finans.mynet.com/doviz/",
       "CheckIntervalSeconds": 60
     }
   }
   ```

4. **Çalıştırın:**
   ```bash
   cd WebChangeNotifier
   dotnet run
   ```

## 💬 Telegram Bot Kurulumu

1. [@BotFather](https://t.me/botfather)'a gidin ve `/newbot` yazın
2. Bot ismini ve kullanıcı adını belirleyin
3. Size verilen token'ı `appsettings.json`'a ekleyin
4. Chat ID'nizi öğrenmek için [@userinfobot](https://t.me/userinfobot)'a mesaj atın

## ⚙️ Yapılandırma

| Parametre | Açıklama | Varsayılan |
|-----------|----------|------------|
| `BotToken` | Telegram Bot API token'ı | - |
| `ChatId` | Bildirimlerin gönderileceği chat ID | - |
| `Url` | İzlenecek döviz sayfası URL'si | Mynet Finans |
| `CheckIntervalSeconds` | Kontrol aralığı (saniye) | 60 |

## 📝 Lisans

MIT License - Detaylar için [LICENSE](LICENSE) dosyasına bakın.

## 🤝 Katkıda Bulunma

Pull request'ler kabul edilir! Büyük değişiklikler için önce bir issue açmanızı öneririz.
