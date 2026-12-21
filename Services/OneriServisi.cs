using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using GonulluYonetim.Data;
using GonulluYonetim.Entities;
using Microsoft.EntityFrameworkCore;

namespace GonulluYonetim.Services
{
    // Arayüz: iki farklı öneri yöntemi aynı şekilde çağrılır (çok biçimlilik)
    public interface IOneriServisi
    {
        Task<string> OnerAsync(Etkinlik etkinlik, List<Gonullu> adaylar);
    }

    // Ollama çalışmıyorsa kullanılan yedek yöntem
    public class KuralTabanliOneri : IOneriServisi
    {
        public Task<string> OnerAsync(Etkinlik etkinlik, List<Gonullu> adaylar)
        {
            var satirlar = adaylar
                .Select(a => new { a.AdSoyad, Puan = a.Yetenekler.Count * 10 + a.Katilimlar.Sum(k => k.Saat), a.Yetenekler })
                .OrderByDescending(a => a.Puan).Take(3)
                .Select((a, i) => $"{i + 1}. {a.AdSoyad} (puan {a.Puan:0}) - yetenekler: {string.Join(", ", a.Yetenekler.Select(y => y.Ad))}");
            return Task.FromResult(string.Join(Environment.NewLine, satirlar));
        }
    }

    // Bilgisayarda çalışan yerel model (Ollama): anahtar ve internet gerektirmez
    public class OllamaOneri : IOneriServisi
    {
        private const string Model = "gemma3:4b";
        private static readonly HttpClient Istemci = new HttpClient { Timeout = TimeSpan.FromMinutes(3) };

        public async Task<string> OnerAsync(Etkinlik etkinlik, List<Gonullu> adaylar)
        {
            // Ad, telefon ve e-posta modele verilmez; yalnızca üye numarası
            var liste = string.Join("\n", adaylar.Select(a =>
                $"#{a.Id}: yetenekler={string.Join(", ", a.Yetenekler.Select(y => y.Ad))}; toplam saat={a.Katilimlar.Sum(k => k.Saat)}"));
            var istem = $"Etkinlik: {etkinlik.Ad}. Açıklama: {etkinlik.Aciklama}. Konum: {etkinlik.Konum}.\nAdaylar:\n{liste}\n\n" +
                        "Bu etkinliğe en uygun 3 adayı seç. Yanıtını TAM OLARAK şu biçimde, her aday için tek satır olacak şekilde yaz ve başka hiçbir şey yazma:\n" +
                        "1. #numara - Puan: 85/100 - Gerekçe: tek cümle\n2. #numara - Puan: 70/100 - Gerekçe: tek cümle\n3. #numara - Puan: 55/100 - Gerekçe: tek cümle\n" +
                        "Puan 0 ile 100 arasında bir tam sayı olmalı ve büyükten küçüğe sıralı olmalı. Yalnızca listedeki bilgileri kullan. Türkçe yaz.";

            // Küçük modeller biçimi bazen atlar; puan yoksa bir kez daha denenir
            string metin = "";
            for (int deneme = 0; deneme < 2; deneme++)
            {
                var govde = JsonSerializer.Serialize(new { model = Model, prompt = istem, stream = false, options = new { temperature = 0.2 } });
                using var icerik = new StringContent(govde, Encoding.UTF8, "application/json");
                using var cevap = await Istemci.PostAsync("http://localhost:11434/api/generate", icerik);
                if (!cevap.IsSuccessStatusCode)
                    throw new HttpRequestException($"Ollama yanıtı: {(int)cevap.StatusCode} {await cevap.Content.ReadAsStringAsync()}");

                using var json = JsonDocument.Parse(await cevap.Content.ReadAsStringAsync());
                metin = json.RootElement.GetProperty("response").GetString();
                if (Regex.Matches(metin, @"Puan:\s*\d+").Count >= 2) break;
            }

            // Numaraları isimlere çeviriyoruz
            return Regex.Replace(metin, @"#(\d+)", m =>
                adaylar.FirstOrDefault(a => a.Id.ToString() == m.Groups[1].Value)?.AdSoyad ?? m.Value)
                .Replace("**", "").Replace("\n", Environment.NewLine);
        }
    }

    public static class OneriVerisi
    {
        public static List<Gonullu> Adaylar()
        {
            using var db = new AppDbContext();
            return db.Gonulluler.Include(g => g.Yetenekler).Include(g => g.Katilimlar)
                .Where(g => g.Aktif).ToList();
        }
    }
}
