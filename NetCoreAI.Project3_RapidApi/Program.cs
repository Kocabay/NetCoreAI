using NetCoreAI.Project3_RapidApi.ViewModels;                // API'den gelen veriyi karşılayacak ViewModel sınıfı
using Newtonsoft.Json;                                      // JSON verisini C# nesnesine çevirmek için

var client = new HttpClient();                              // HTTP istekleri göndermek için HttpClient oluşturulur
List<ApiSeriesViewModel> apiSeriesViewModels = new();       // Dizi/seri verilerini tutacak liste tanımlanır

var request = new HttpRequestMessage                        // HTTP isteği oluşturulur
{
    Method = HttpMethod.Get,                                // API'ye GET isteği gönderileceği belirtilir
    RequestUri = new Uri("https://imdb-top-100-movies.p.rapidapi.com/series/"), // İstek atılacak API adresi
    Headers =
    {
        { "x-rapidapi-key", "826d75534bmshec1118a646372c2p116bccjsne022bea76a48" }, // RapidAPI için API anahtarı
        { "x-rapidapi-host", "imdb-top-100-movies.p.rapidapi.com" },              // RapidAPI host bilgisi
    },
};

using (var response = await client.SendAsync(request))      // İstek API'ye gönderilir ve cevap beklenir
{
    response.EnsureSuccessStatusCode();                     // HTTP durum kodu 200 değilse hata fırlatır

    var body = await response.Content.ReadAsStringAsync();  // API'den dönen JSON veri string olarak alınır

    apiSeriesViewModels = JsonConvert
        .DeserializeObject<List<ApiSeriesViewModel>>(body); // JSON → List<ApiSeriesViewModel> dönüşümü yapılır

    foreach (var series in apiSeriesViewModels)             // Gelen tüm diziler/seriler tek tek dolaşılır
    {
        Console.WriteLine(                                  // Konsola seri bilgileri yazdırılır
            series.rank + "-" +                              // Dizinin sıralaması
            series.title + "-" +                             // Dizinin adı
            "Film Puanı: " + series.rating + "-" +           // IMDb puanı
            "Yapım Yılı: " + series.year                     // Yapım yılı
        );
    }
}

Console.ReadLine();                                         // Konsolun hemen kapanmaması için bekletir
