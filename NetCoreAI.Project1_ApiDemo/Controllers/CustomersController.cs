using Microsoft.AspNetCore.Mvc;
using NetCoreAI.Project1_ApiDemo.Context;
using NetCoreAI.Project1_ApiDemo.Entities;

namespace NetCoreAI.Project1_ApiDemo.Controllers
{
    [Route("api/[controller]")]
    // Bu controller için URL rotasını "api/customers" şeklinde ayarlar.

    [ApiController]
    // API davranışlarını aktifleştirir (model binding, validation vb.)

    public class CustomersController : ControllerBase
    {
        private readonly ApiContext _context;

        public CustomersController(ApiContext context)
        {
            _context = context;
            // ApiContext dependency injection ile alınır ve _context'e atanır.
        }

        [HttpGet]
        // GET /api/customers → tüm müşterileri listeler.

        public IActionResult CustomerList()
        {
            var value = _context.Customers.ToList();
            // Veritabanındaki tüm Customer kayıtlarını çeker.

            return Ok(value);
            // 200 OK + listeyi döner.
        }

        [HttpPost]
        // POST /api/customers → yeni müşteri ekler.

        public IActionResult CreateCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            // Yeni müşteri nesnesini EF Core takip listesine ekler.

            _context.SaveChanges();
            // Değişikliği veritabanına kaydeder.

            return Ok("Müşteri Ekleme İşlemi Başarıyla Tamamlandı.");
            // Başarılı mesaj döner.
        }

        [HttpDelete]
        // DELETE /api/customers?id=1 → belirli müşteriyi siler.

        public IActionResult DeleteCustomer(int id)
        {
            var value = _context.Customers.Find(id);
            // Verilen id'ye göre müşteri bulur.

            _context.Customers.Remove(value);
            // Bulunan müşteriyi siler.

            _context.SaveChanges();
            // Değişikliği veritabanına işler.

            return Ok("Müşteri Silme İşlemi Başarıyla Tamamlandı.");
        }

        [HttpGet("GetCustomer")]
        // GET /api/customers/GetCustomer?id=1 → tek müşteriyi getirir.

        public IActionResult GetCustomer(int id)
        {
            var value = _context.Customers.Find(id);
            // Id ile müşteri arar.

            return Ok(value);
            // Bulunan müşteriyi döner.
        }

        [HttpPut]
        // PUT /api/customers → müşteri güncelleme işlemi

        public IActionResult UpdateCustomer(Customer customer)
        {
            var value = _context.Customers.Update(customer);
            // Gönderilen müşteri nesnesini günceller.

            _context.SaveChanges();
            // Güncellemeyi veritabanına kaydeder.

            return Ok("Müşteri Güncelleme İşlemi Başarıyla Tamamlandı.");
        }
    }
}