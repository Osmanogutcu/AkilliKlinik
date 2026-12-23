using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using AkilliKlinik.Data;
using AkilliKlinik.Entities;
using AkilliKlinik.Interfaces;

namespace AkilliKlinik.Services;

public class KlinikAiService : IKlinikAiService
{
    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(60)
    };

    private readonly string _provider;
    private readonly string _ollamaUrl;
    private readonly string _ollamaModel;
    private readonly string _geminiApiKey;
    private readonly string _geminiModel;

    public KlinikAiService()
    {
        try
        {
            var aiSection = AppConfiguration.Current.GetSection("AiSettings");
            _provider = aiSection["Provider"] ?? "Ollama";
            _ollamaUrl = aiSection["OllamaUrl"] ?? "http://localhost:11434/api/generate";
            _ollamaModel = aiSection["OllamaModel"] ?? "phi3.5";
            _geminiApiKey = aiSection["GeminiApiKey"] ?? string.Empty;
            _geminiModel = aiSection["GeminiModel"] ?? "gemini-2.5-flash";
        }
        catch
        {
            _provider = "Ollama";
            _ollamaUrl = "http://localhost:11434/api/generate";
            _ollamaModel = "phi3.5";
            _geminiApiKey = string.Empty;
            _geminiModel = "gemini-2.5-flash";
        }
    }

    public async Task<string> PoliklinikVeOnTaniOnerAsync(string sikayet, DateTime dogumTarihi, string kronikHastaliklar)
    {
        if (string.IsNullOrWhiteSpace(sikayet))
        {
            return "Lütfen poliklinik ve ön tanı önerisi için hasta şikayetini giriniz.";
        }

        int yas = YasHesapla(dogumTarihi);
        string kronik = string.IsNullOrWhiteSpace(kronikHastaliklar) ? "Belirtilmedi" : kronikHastaliklar;

        string prompt =
            $"Sen bir klinik karar destek asistanısın. Yanıtını Türkçe, kısa, maddeli ve anlaşılır ver. Kesin tanı koymadığını, önerinin yalnızca hekim değerlendirmesine yardımcı olduğunu belirt.\n" +
            $"Hasta Yaşı: {yas}\n" +
            $"Kronik Hastalıklar: {kronik}\n" +
            $"Şikayet: {sikayet}\n" +
            $"Lütfen önerilen poliklinik/branş, olası ön tanılar ve aciliyet değerlendirmesini yaz.";

        return await IstekGonderAsync(prompt);
    }

    public async Task<string> IlacAlerjiVeEtkilesimAnaliziAsync(Hasta hasta, List<Ilac> secilenIlaclar)
    {
        if (hasta == null)
        {
            return "Analiz için hasta bilgisi bulunamadı.";
        }

        if (secilenIlaclar == null || !secilenIlaclar.Any())
        {
            return "Analiz için en az bir ilaç seçilmelidir.";
        }

        string ilacListesi = string.Join(", ", secilenIlaclar.Select(i => $"{i.Ad} ({i.EtkenMadde})"));
        string alerjiler = string.IsNullOrWhiteSpace(hasta.Alerjiler) ? "Yok" : hasta.Alerjiler;
        string kronik = string.IsNullOrWhiteSpace(hasta.KronikHastaliklar) ? "Yok" : hasta.KronikHastaliklar;

        string prompt =
            $"Sen bir klinik farmakoloji karar destek asistanısın. Yanıtını Türkçe, kısa ve maddeli ver. Yanıtın yalnızca hekim değerlendirmesine yardımcı bilgilendirme niteliğinde olduğunu belirt.\n" +
            $"Hasta: Anonim Hasta (KVKK Maskeli), Yaş: {YasHesapla(hasta.DogumTarihi)}\n" +
            $"Bilinen Alerjiler: {alerjiler}\n" +
            $"Kronik Hastalıklar: {kronik}\n" +
            $"Reçete Edilmesi Planlanan İlaçlar: {ilacListesi}\n" +
            $"Lütfen alerji riski, ilaç-ilaç etkileşimi ve kronik hastalıklarla olası kontrendikasyonları analiz et.";

        return await IstekGonderAsync(prompt);
    }

    public async Task<string> HastaGecmisiOzetleAsync(Hasta hasta, List<Muayene> gecmisMuayeneler)
    {
        if (hasta == null)
        {
            return "Özetleme için hasta bilgisi bulunamadı.";
        }

        if (gecmisMuayeneler == null || !gecmisMuayeneler.Any())
        {
            return "Hastaya ait geçmiş muayene kaydı bulunmamaktadır.";
        }

        var gecmisSatirlari = gecmisMuayeneler.Select(m =>
            $"- Tarih: {m.MuayeneTarihi:dd.MM.yyyy}, Tanı Kodu: {m.TaniKodu}, Teşhis: {m.Teshis}, Doktor Notu: {m.DoktorNotu ?? "Yok"}");

        string prompt =
            $"Sen bir klinik karar destek asistanısın. Yanıtını Türkçe, kısa ve hekim için hızlı okunabilir bir özet olarak ver. Özetin yalnızca hekim değerlendirmesine yardımcı bilgilendirme niteliğinde olduğunu belirt.\n" +
            $"Hasta: Anonim Hasta (KVKK Maskeli), Yaş: {YasHesapla(hasta.DogumTarihi)}, Kan Grubu: {hasta.KanGrubu}\n" +
            $"Alerjiler: {hasta.Alerjiler ?? "Yok"}\n" +
            $"Kronik Hastalıklar: {hasta.KronikHastaliklar ?? "Yok"}\n" +
            $"Geçmiş Muayeneler:\n{string.Join("\n", gecmisSatirlari)}\n" +
            $"Lütfen hastanın klinik geçmişini, tekrarlayan şikayet/tanıları ve dikkat edilmesi gereken noktaları özetle.";

        return await IstekGonderAsync(prompt);
    }

    public async Task<string> HastaBilgilendirmeNotuUretAsync(Hasta hasta, List<Ilac> secilenIlaclar, string teshis)
    {
        if (hasta == null)
        {
            return "Bilgilendirme notu oluşturmak için hasta bilgisi bulunamadı.";
        }

        if (string.IsNullOrWhiteSpace(teshis))
        {
            return "Hasta bilgilendirme notu için teşhis bilgisi girilmelidir.";
        }

        string ilacBilgisi = secilenIlaclar != null && secilenIlaclar.Any()
            ? string.Join(", ", secilenIlaclar.Select(i => $"{i.Ad} ({i.EtkenMadde})"))
            : "Reçete edilen ilaç bulunmamaktadır";

        string alerjiler = string.IsNullOrWhiteSpace(hasta.Alerjiler) ? "Yok" : hasta.Alerjiler;
        string kronik = string.IsNullOrWhiteSpace(hasta.KronikHastaliklar) ? "Yok" : hasta.KronikHastaliklar;

        string prompt =
            $"Sen bir klinik hasta bilgilendirme asistanısın. Tıbbi terimleri sadeleştirerek hastanın kolayca anlayacağı, sıcak, net ve maddeli bir Türkçe bilgilendirme notu yaz. Bu notun hekim tavsiyesinin yerine geçmediğini, yalnızca bilgilendirme amaçlı olduğunu belirt.\n" +
            $"Hasta: Anonim Hasta (KVKK Maskeli), Yaş: {YasHesapla(hasta.DogumTarihi)}\n" +
            $"Teşhis: {teshis}\n" +
            $"Yazılan İlaçlar: {ilacBilgisi}\n" +
            $"Bilinen Alerjiler: {alerjiler}\n" +
            $"Kronik Hastalıklar: {kronik}\n" +
            $"Notun içinde: teşhisin kısa açıklaması, ilaç kullanımında dikkat edilecek hususlar, alerji/yan etki uyarıları ve acil doktora başvurulması gereken durumlar yer alsın.";

        return await IstekGonderAsync(prompt);
    }

    public async Task<string> DogalDilFiltreIsteAsync(string kullaniciCumlesi)
    {
        if (string.IsNullOrWhiteSpace(kullaniciCumlesi))
        {
            return "Lütfen randevu filtreleme için bir arama cümlesi giriniz.";
        }

        string bugun = DateTime.Today.ToString("yyyy-MM-dd");

        string prompt =
            $"Sen bir klinik randevu filtreleme ayrıştırıcısısın. Kullanıcının Türkçe doğal dil cümlesini yalnızca geçerli JSON nesnesine dönüştür ve başka hiçbir açıklama yazma.\n" +
            $"Bugünün tarihi: {bugun}\n" +
            $"Beklenen JSON şeması:\n" +
            $"{{\"doktorAdi\": null, \"brans\": null, \"tarih\": null, \"durum\": null}}\n" +
            $"Kurallar:\n" +
            $"- tarih alanı yalnızca YYYY-MM-DD formatında veya null olmalı (bugün={bugun}, yarın={DateTime.Today.AddDays(1):yyyy-MM-dd}).\n" +
            $"- durum alanı yalnızca 'Bekliyor', 'Muayenede', 'Tamamlandi', 'IptalEdildi' veya null olmalı.\n" +
            $"- Belirtilmeyen alanlar null bırakılmalı.\n" +
            $"Kullanıcı cümlesi: {kullaniciCumlesi}";

        return await IstekGonderAsync(prompt);
    }

    private async Task<string> IstekGonderAsync(string prompt)
    {
        string maskeliPrompt = KisiselVerileriMaskele(prompt);

        if (string.Equals(_provider, "Gemini", StringComparison.OrdinalIgnoreCase))
        {
            return await GeminiIstekGonderAsync(maskeliPrompt);
        }

        return await OllamaIstekGonderAsync(maskeliPrompt);
    }

    private static string KisiselVerileriMaskele(string metin)
    {
        if (string.IsNullOrEmpty(metin))
        {
            return metin;
        }

        string sonuc = Regex.Replace(metin, @"\b[1-9]\d{10}\b", "[TC-MASKELİ]");
        sonuc = Regex.Replace(sonuc, @"(?:\+90|0)?\s*5\d{2}[\s-]?\d{3}[\s-]?\d{2}[\s-]?\d{2}\b", "[TEL-MASKELİ]");
        sonuc = Regex.Replace(sonuc, @"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}", "[EPOSTA-MASKELİ]");
        return sonuc;
    }

    private async Task<string> OllamaIstekGonderAsync(string prompt)
    {
        try
        {
            var payload = new
            {
                model = _ollamaModel,
                prompt,
                stream = false
            };

            string json = JsonSerializer.Serialize(payload);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync(_ollamaUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                return $"Yerel Ollama servisinden hata döndü (HTTP {(int)response.StatusCode}). '{_ollamaModel}' modelinin yüklü olduğundan emin olunuz.";
            }

            string responseBody = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseBody);

            if (doc.RootElement.TryGetProperty("response", out var responseProp))
            {
                return responseProp.GetString() ?? "Yapay zeka servisi boş yanıt döndürdü.";
            }

            return "Ollama servisinden beklenen formatta yanıt alınamadı.";
        }
        catch (HttpRequestException)
        {
            return $"Yerel Ollama servisine bağlanılamadı ({_ollamaUrl}). Ollama uygulamasının çalıştığından emin olun veya appsettings.json dosyasından Gemini sağlayıcısına geçin.";
        }
        catch (TaskCanceledException)
        {
            return "Ollama servisinden yanıt alınırken zaman aşımı oluştu. Lütfen yerel modelin durumunu kontrol ediniz.";
        }
        catch (Exception ex)
        {
            return $"Ollama isteği sırasında beklenmeyen bir hata oluştu: {ex.Message}";
        }
    }

    private async Task<string> GeminiIstekGonderAsync(string prompt)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_geminiApiKey))
            {
                return "Gemini API anahtarı tanımlanmamış. Lütfen appsettings.json dosyasındaki AiSettings:GeminiApiKey alanını doldurunuz.";
            }

            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_geminiModel}:generateContent?key={_geminiApiKey}";

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            string json = JsonSerializer.Serialize(payload);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                return $"Gemini API isteği başarısız oldu (HTTP {(int)response.StatusCode}). API anahtarınızı ve model adını kontrol ediniz.";
            }

            string responseBody = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseBody);

            if (doc.RootElement.TryGetProperty("candidates", out var candidates)
                && candidates.GetArrayLength() > 0)
            {
                var firstCandidate = candidates[0];
                if (firstCandidate.TryGetProperty("content", out var contentElement)
                    && contentElement.TryGetProperty("parts", out var parts)
                    && parts.GetArrayLength() > 0
                    && parts[0].TryGetProperty("text", out var textProp))
                {
                    return textProp.GetString() ?? "Gemini servisi boş yanıt döndürdü.";
                }
            }

            return "Gemini API'den beklenen formatta yanıt alınamadı.";
        }
        catch (HttpRequestException)
        {
            return "Gemini API servisine bağlanılamadı. İnternet bağlantınızı kontrol ediniz.";
        }
        catch (TaskCanceledException)
        {
            return "Gemini API isteği zaman aşımına uğradı. Lütfen tekrar deneyiniz.";
        }
        catch (Exception ex)
        {
            return $"Gemini API isteği sırasında beklenmeyen bir hata oluştu: {ex.Message}";
        }
    }

    private int YasHesapla(DateTime dogumTarihi)
    {
        var bugun = DateTime.Today;
        int yas = bugun.Year - dogumTarihi.Year;
        if (dogumTarihi.Date > bugun.AddYears(-yas))
        {
            yas--;
        }

        return Math.Max(0, yas);
    }
}

