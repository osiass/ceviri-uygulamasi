using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static HttpClient client = new HttpClient();

    static async Task Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("ÇEVİRİ UYGULAMASI");

            Console.Write("Metin gir (q çıkış): ");
            string metin = Console.ReadLine();

            if (metin.ToLower() == "q")
                break;

            Console.WriteLine("1-İngilizce");
            Console.WriteLine("2-İspanyolca");
            Console.WriteLine("3-Almanca");
            Console.Write("Seçim: ");

            string secim = Console.ReadLine();
            string hedefDil = ""; 

            if (secim == "1")
                hedefDil = "en"; 
            else if (secim == "2")
                hedefDil = "es"; 
            else if (secim == "3")
                hedefDil = "de"; 
            else
            {
                Console.WriteLine("Geçersiz seçim yaptınız, varsayılan olarak İngilizce seçildi.");
                hedefDil = "en";
            }

            string sonuc = await Cevir(metin, hedefDil);

            Console.WriteLine("\nSonuç: " + sonuc);
            Console.ReadLine();
        }
    }

    static async Task<string> Cevir(string metin, string hedefDil)
    {
        string encoded = Uri.EscapeDataString(metin);

        string url =
            $"https://translate.googleapis.com/translate_a/single?client=gtx&sl=tr&tl={hedefDil}&dt=t&q={encoded}";

        var response = await client.GetStringAsync(url);
        //googledan gelen çeviri json formatında onun için dönüştüreceğiz
        using JsonDocument doc = JsonDocument.Parse(response);

        var resultArray = doc.RootElement[0];

        List<string> parcaliCeviri = new List<string>();

        foreach (var item in resultArray.EnumerateArray())
        {
            if (item.GetArrayLength() > 0)
            {
                string text = item[0].GetString();
                if (!string.IsNullOrEmpty(text))
                    parcaliCeviri.Add(text);
            }
        }

        return string.Join("", parcaliCeviri);
    }
}
