using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Telegram.Bot;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace WebChangeNotifier
{
    public class AppSettings
    {
        public TelegramSettings Telegram { get; set; } = new();
        public GeneralSettings Settings { get; set; } = new();
    }

    public class TelegramSettings
    {
        public string BotToken { get; set; } = "";
        public long ChatId { get; set; }
    }

    public class GeneralSettings
    {
        public string Url { get; set; } = "https://finans.mynet.com/doviz/";
        public int CheckIntervalSeconds { get; set; } = 60;
    }

    class Program
    {
        static string lastUsd = "";

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Ayarları yükle
            var settings = LoadSettings();
            if (settings == null)
            {
                Console.WriteLine("❌ Ayarlar yüklenemedi! appsettings.json dosyasını kontrol edin.");
                Console.WriteLine("   appsettings.example.json dosyasını kopyalayıp appsettings.json olarak kaydedin.");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("💰 Mynet Finans USD kuru izleme sistemi başlatıldı...");
            Console.WriteLine($"🔗 İzlenen Sayfa: {settings.Settings.Url}");
            Console.WriteLine($"⏱️  Kontrol Aralığı: {settings.Settings.CheckIntervalSeconds} saniye\n");

            var bot = new TelegramBotClient(settings.Telegram.BotToken);
            var chromeOptions = new ChromeOptions();

            // Headless modu aktif et (arka planda çalışsın)
            chromeOptions.AddArgument("--headless");
            chromeOptions.AddArgument("--disable-gpu");
            chromeOptions.AddArgument("--log-level=3");
            chromeOptions.AddArgument("--no-sandbox");
            chromeOptions.AddArgument("--disable-dev-shm-usage");
            chromeOptions.AddArgument("--window-size=1920,1080");

            try
            {
                await bot.SendTextMessageAsync(settings.Telegram.ChatId, "💹 USD kuru izleme sistemi başlatıldı!");
                Console.WriteLine("✓ Telegram bağlantısı başarılı\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Telegram bağlantı hatası: {ex.Message}");
                Console.ReadLine();
                return;
            }

            int checkCount = 0;

            while (true)
            {
                using (IWebDriver driver = new ChromeDriver(chromeOptions))
                {
                    try
                    {
                        checkCount++;
                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] #{checkCount} - Sayfa kontrol ediliyor...");

                        driver.Navigate().GoToUrl(settings.Settings.Url);

                        // Sayfanın yüklenmesini bekle
                        await Task.Delay(3000);

                        // USD kurunu çek - class name ile
                        string? usdRate = null;

                        try
                        {
                            // dynamic-price-USDTRY class'ını kullan
                            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                            IWebElement usdElement = wait.Until(d =>
                                d.FindElement(By.ClassName("dynamic-price-USDTRY")));

                            usdRate = usdElement.Text.Trim();
                            Console.WriteLine($"✓ USD Kuru okundu: {usdRate}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ USD elementi okunamadı: {ex.Message}");
                        }

                        // Kur kontrolü ve bildirim
                        if (!string.IsNullOrEmpty(usdRate))
                        {
                            if (string.IsNullOrEmpty(lastUsd))
                            {
                                // İlk çalışma
                                lastUsd = usdRate;
                                string startMsg = $"📊 Başlangıç USD kuru: {usdRate} ₺";
                                await bot.SendTextMessageAsync(settings.Telegram.ChatId, startMsg);
                                Console.WriteLine($"  → {startMsg}");
                            }
                            else if (lastUsd != usdRate)
                            {
                                // Kur değişti
                                string changeMsg = $"⚠️ USD KURU DEĞİŞTİ!\n\n" +
                                                   $"Önceki: {lastUsd} ₺\n" +
                                                   $"Yeni: {usdRate} ₺\n\n" +
                                                   $"🕐 {DateTime.Now:dd.MM.yyyy HH:mm:ss}";

                                await bot.SendTextMessageAsync(settings.Telegram.ChatId, changeMsg);
                                Console.WriteLine($"  → 🔔 DEĞİŞİKLİK TESPİT EDİLDİ!");
                                Console.WriteLine($"     Önceki: {lastUsd} ₺");
                                Console.WriteLine($"     Yeni: {usdRate} ₺");

                                lastUsd = usdRate;
                            }
                            else
                            {
                                Console.WriteLine($"  → Kur aynı: {usdRate} ₺");
                            }
                        }
                        else
                        {
                            Console.WriteLine("  → ⚠️ Kur bilgisi alınamadı");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Hata: {ex.Message}");
                        try
                        {
                            await bot.SendTextMessageAsync(settings.Telegram.ChatId, $"🚨 Sistem Hatası: {ex.Message}");
                        }
                        catch { }
                    }
                }

                // Belirlenen süre kadar bekle
                Console.WriteLine($"⏱️  {settings.Settings.CheckIntervalSeconds} saniye bekleniyor...\n");
                await Task.Delay(TimeSpan.FromSeconds(settings.Settings.CheckIntervalSeconds));
            }
        }

        static AppSettings? LoadSettings()
        {
            try
            {
                // Önce proje ana dizininde ara
                string configPath = "appsettings.json";
                
                // Eğer dosya yoksa, bir üst dizinde ara (development ortamı için)
                if (!File.Exists(configPath))
                {
                    configPath = Path.Combine("..", "appsettings.json");
                }

                if (!File.Exists(configPath))
                {
                    Console.WriteLine($"❌ appsettings.json bulunamadı!");
                    return null;
                }

                string json = File.ReadAllText(configPath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                return JsonSerializer.Deserialize<AppSettings>(json, options);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ayar dosyası okuma hatası: {ex.Message}");
                return null;
            }
        }
    }
}