using Microsoft.AspNetCore.Mvc;                                      // MVC controller ve IActionResult için
using NetCoreAI.Project2_ApiConsumeUI.Dtos;                          // DTO sınıflarını kullanmak için
using Newtonsoft.Json;                                               // JSON serialize / deserialize işlemleri için
using System.Text;                                                   // Encoding.UTF8 için

namespace NetCoreAI.Project2_ApiConsumeUI.Controllers
{
    public class CustomerController : Controller                    // Customer işlemlerini yöneten controller
    {
        private readonly IHttpClientFactory _httpClientFactory;     // HttpClient üretmek için factory

        public CustomerController(IHttpClientFactory httpClientFactory) // Constructor (Dependency Injection)
        {
            _httpClientFactory = httpClientFactory;                 // Factory nesnesini alır
        }

        public async Task<IActionResult> CustomerList()              // Müşteri listeleme action'ı
        {
            var client = _httpClientFactory.CreateClient();         // Yeni bir HttpClient oluşturur
            var responseMessage = await client.GetAsync("https://localhost:7142/api/Customers"); // API'den GET isteği

            if (responseMessage.IsSuccessStatusCode)                 // İstek başarılıysa
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync(); // JSON verisini string olarak alır
                var values = JsonConvert.DeserializeObject<List<ResultCustomerDto>>(jsonData); // JSON → DTO listesi
                return View(values);                                 // View'a müşteri listesini gönderir
            }
            return View();                                           // Hata durumunda boş view döner
        }

        [HttpGet]
        public IActionResult CreateCustomer()                        // Müşteri ekleme sayfasını açar
        {
            return View();                                           // CreateCustomer view'ını döner
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomer(CreateCustomerDto createCustomerDto) // Yeni müşteri ekleme
        {
            var client = _httpClientFactory.CreateClient();         // HttpClient oluşturur
            var jsonData = JsonConvert.SerializeObject(createCustomerDto); // DTO → JSON
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json"); // JSON içeriği hazırlar
            var responseMessage = await client.PostAsync("https://localhost:7142/api/Customers", stringContent); // API'ye POST isteği

            if (responseMessage.IsSuccessStatusCode)                 // Kayıt başarılıysa
            {
                return RedirectToAction("CustomerList");            // Liste sayfasına yönlendirir
            }
            return View();                                           // Hata varsa tekrar view döner
        }

        public async Task<IActionResult> DeleteCustomer(int id)      // Müşteri silme işlemi
        {
            var client = _httpClientFactory.CreateClient();         // HttpClient oluşturur
            var responseMessage = await client.DeleteAsync("https://localhost:7142/api/Customers?id=" + id); // API'ye DELETE isteği

            if (responseMessage.IsSuccessStatusCode)                 // Silme başarılıysa
            {
                return RedirectToAction("CustomerList");            // Listeye yönlendirir
            }
            return View();                                           // Hata durumunda view döner
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCustomer(int id)      // Güncelleme sayfasını açar
        {
            var client = _httpClientFactory.CreateClient();         // HttpClient oluşturur
            var responseMessage = await client.GetAsync("https://localhost:7142/api/Customers/GetCustomer?id=" + id); // API'den müşteri getirir

            if (responseMessage.IsSuccessStatusCode)                 // İşlem başarılıysa
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync(); // JSON verisini alır
                var values = JsonConvert.DeserializeObject<GetByIdCustomerDto>(jsonData); // JSON → DTO
                return View(values);                                 // View'a müşteri bilgilerini gönderir
            }
            return View();                                           // Hata durumunda boş view döner
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCustomer(UpdateCustomerDto updateCustomerDto) // Güncelleme işlemi
        {
            var client = _httpClientFactory.CreateClient();         // HttpClient oluşturur
            var jsonData = JsonConvert.SerializeObject(updateCustomerDto); // DTO → JSON
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json"); // JSON içeriği hazırlar
            var responseMessage = await client.PutAsync("https://localhost:7142/api/Customers", stringContent); // API'ye PUT isteği

            if (responseMessage.IsSuccessStatusCode)                 // Güncelleme başarılıysa
            {
                return RedirectToAction("CustomerList");            // Listeye yönlendirir
            }
            return View();                                           // Hata durumunda view döner
        }
    }
}