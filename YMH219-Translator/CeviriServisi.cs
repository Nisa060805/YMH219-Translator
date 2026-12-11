using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace YMH219_Translator
{
    public class CeviriServisi
    {
        private readonly HttpClient _httpClient;

        public CeviriServisi()
        {
            _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        }

        public async Task<string> CevirAsync(string metin, string kaynakDilKodu, string hedefDilKodu)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Lütfen çevrilecek bir metin giriniz.");

            if (kaynakDilKodu == hedefDilKodu)
                return metin;

            string kodlanmisMetin = Uri.EscapeDataString(metin);
            string url = $"https://api.mymemory.translated.net/get?q={kodlanmisMetin}&langpair={kaynakDilKodu}|{hedefDilKodu}";

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string jsonCevap = await response.Content.ReadAsStringAsync();

                using JsonDocument doc = JsonDocument.Parse(jsonCevap);
                JsonElement root = doc.RootElement;

                if (root.TryGetProperty("responseData", out JsonElement responseData) &&
                    responseData.TryGetProperty("translatedText", out JsonElement translatedText))
                {
                    string sonuc = translatedText.GetString() ?? "";
                    return string.IsNullOrWhiteSpace(sonuc) ? "Çeviri sonucu boş döndü." : sonuc;
                }
                throw new Exception("API yanıt formatı beklenenden farklı.");
            }
            catch (HttpRequestException)
            {
                throw new Exception("İnternet bağlantısı yok veya çeviri sunucusuna ulaşılamıyor. Lütfen bağlantınızı kontrol edin.");
            }
            catch (TaskCanceledException)
            {
                throw new Exception("İstek zaman aşımına uğradı. Lütfen tekrar deneyin.");
            }
            catch (JsonException)
            {
                throw new Exception("Servisten gelen veri çözümlenemedi.");
            }
        }
    }
}
